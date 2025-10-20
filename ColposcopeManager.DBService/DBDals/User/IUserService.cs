using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBModels.Authoritys;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.DBService.DBModels.User;
using DBBaseLibrary.DBAdapter;
using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBDals.User
{
    public interface IUserService
    {
        bool IsExit(string keyName, string keyValue);
        AccountModel AddUser(AccountModel userModel);
        List<AccountModel> GetUserList();
        /// <summary>
        /// 根据过滤项获取对应的总数
        /// </summary>
        int GetUserListTotal(string doctorName);
        /// <summary>
        /// 分页获取对应数据
        /// </summary>
        List<AccountModel> GetUserList(int pageNumber, int pageSize, string doctorName);
        Task<AccountModel> Login(AccountModel userModel);
        UserModel GetUserAuthorities(string userId);
        AccountModel GetUserModel(AccountModel userModel);
        AccountModel UpdateUser(AccountModel user);
        string UpdateUserPassword(string username, string password);
        bool DeleteUser(AccountModel model);
        AccountModel GetUserModel(string userName);
    }
    public class UserService : IUserService
    {
        private readonly string dbType = DBConnectUtil.DBType;
        private readonly string connectionString = DBConnectUtil.DBConnectionString;
        private string tableName = "user_info_accounts";
        private readonly IUserSessionService _userSession;
        private readonly IDictionaryService _dictionaryService;
        public UserService(IUserSessionService userSession, IDictionaryService dictionaryService)
        {
            _userSession = userSession;
            _dictionaryService = dictionaryService;
        }
        public UserModel GetUserAuthorities(string userId)
        {
            string sql = @"select b.UserName,b.Role,b.Name,
    MAX(case when a.DictionatyId = 1 then 1 else 0 end) as AddUserAuthority,
    MAX(case when a.DictionatyId = 3 then 1 else 0 end) as DeleteUserAuthority,
    MAX(case when a.DictionatyId = 4 then 1 else 0 end) as AddPatientAuthority,
    MAX(case when a.DictionatyId = 5 then 1 else 0 end) as EditPatientAuthority,
    MAX(case when a.DictionatyId = 6 then 1 else 0 end) as DeletePatientAuthority,
    MAX(case when a.DictionatyId = 7 then 1 else 0 end) as AddCaseAuthority,
    MAX(case when a.DictionatyId = 8 then 1 else 0 end) as EditCaseAuthority,
    MAX(case when a.DictionatyId = 9 then 1 else 0 end) as DeleteCaseAuthority
from user_info_accounts b left join user_info_authority a on a.UserId=b.UserName and a.State=1 {0}
group by b.UserName,b.Role,b.Name ";
            sql = string.Format(sql, $"where b.UserName=\"{userId}\"");
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            UserModel model = (UserModel)BuildDataSet.BuildGetObject2(typeof(UserModel), ds);
            return model;
        }
        public Task<AccountModel> Login(AccountModel model)
        {
            string sql = $"select * from {tableName} ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"UserName=\"{model.UserName}\"", $"Password=\"{model.Password}\"", $"State=1" });
            model = (AccountModel)BuildDataSet.BuildGetObject2(model.GetType(), ds);
            return Task.FromResult(model);
        }
        public bool IsExit(string keyName, string keyValue)
        {
            string sql = $"select * from {tableName} ";
            List<string> queryList = new List<string> { $"{keyName}=\"{keyValue}\"" };
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, queryList);
            var list = (AccountModel)BuildDataSet.BuildGetObject2(typeof(AccountModel), ds);
            if (list != null && list.Id > 0)
            {
                return true;
            }
            else
                return false;
        }
        public void AddUserAuthority(AccountModel userModel)
        {
            var dictionarys = _dictionaryService.GetRoleDictionaries((int)userModel.Role);
            UserAuthorityModel model = new UserAuthorityModel();
            model.UserId = userModel.UserName;
            model.CreatorId = userModel.CreatorId;
            model.CreationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            foreach (var dictionary in dictionarys)
            {
                model.DictionatyId = dictionary.DictionatyId;
                DBUtil.InsertObj(dbType, connectionString, model);
            }
        }
        public AccountModel AddUser(AccountModel userModel)
        {
            userModel.CreatorId = _userSession.CurrentUser.UserName;
            userModel.CreationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            int x = DBUtil.InsertObj(dbType, connectionString, userModel);
            if (x > 0)
            {
                AddUserAuthority(userModel);
                return userModel;
            }
            else
            {
                return null;
            }
        }
        public List<AccountModel> GetUserList()
        {
            string sql = $"select * from {tableName} ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"Role=\"2\"", $"State=1" });
            List<AccountModel> list = BuildDataSet.BuildGetList2(typeof(AccountModel), ds).Cast<AccountModel>().ToList();
            return list;
        }
        public int GetUserListTotal(string doctorName)
        {
            int total = 0;
            try
            {
                string sql = "select count(*) from user_info_accounts where Role=2 {0}";
                string whereSql = "";
                if (!string.IsNullOrWhiteSpace(doctorName))
                    whereSql += $"and Name like \"%{doctorName}%\"";
                sql = String.Format(sql, whereSql);
                DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
                if (null != ds && null != ds.Tables && ds.Tables.Count > 0 && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    total = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                }
            }
            catch (Exception e)
            {
            }
            return total;
        }
        public List<AccountModel> GetUserList(int pageNumber, int pageSize, string doctorName)
        {
            int startNumber = (pageNumber - 1) * pageSize;
            int endNumber = pageNumber * pageSize;
            string whereSql = "";
            if (!string.IsNullOrWhiteSpace(doctorName))
                whereSql += $"and Name like \"%{doctorName}%\"";
            string sql = $@"select * from user_info_accounts where Role=2 {whereSql} order by CreationTime desc limit {pageSize} offset {startNumber}";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            List<AccountModel> list = BuildDataSet.BuildGetList2(typeof(AccountModel), ds).Cast<AccountModel>().ToList();
            return list;
        }
        public AccountModel GetUserModel(AccountModel userModel)
        {
            string sql = $"select * from {tableName} ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"UserName=\"{userModel.UserName}\"", $"State=1" });
            userModel = (AccountModel)BuildDataSet.BuildGetObject2(typeof(AccountModel), ds);
            return userModel;
        }
        public AccountModel GetUserModel(string userName)
        {
            string sql = $"select * from {tableName} where UserName=\"{userName}\"";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            return (AccountModel)BuildDataSet.BuildGetObject2(typeof(AccountModel), ds);
        }
        public AccountModel UpdateUser(AccountModel user)
        {
            string whereSql = $" where UserName=\"{user.UserName}\"";
            int x = DBUtil.UpdateObj(dbType, connectionString, user, whereSql);
            return user;
        }
        public string UpdateUserPassword(string username, string password)
        {
            string updateSql = $"update {tableName} set Password=@Password where UserName=\"{username}\"";
            Dictionary<string, Object> keyValues = new Dictionary<string, object>();
            keyValues.Add("@Password", password);
            int x = DBUtil.UpdateObj(dbType, connectionString, updateSql, keyValues);
            if (x > 0)
            {
                return "ok";
            }
            else
                return "error";
        }
        public bool DeleteUser(AccountModel model)
        {
            model.DeleterId = _userSession.CurrentUser.UserName;
            model.DeleteTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string updateSql = @"State=@State";
            string sql = $"update {tableName} set {updateSql} where UserName=\"{model.UserName}\"";
            Dictionary<string, Object> keyValues = new Dictionary<string, object>();
            keyValues.Add("@State", model.State);
            keyValues.Add("@DeleterId", model.DeleterId);
            keyValues.Add("@DeleteTime", model.DeleteTime);
            int x = DBUtil.UpdateObj(dbType, connectionString, sql, keyValues);
            if (x > 0)
                return true;
            else
                return false;
        }
    }
}
