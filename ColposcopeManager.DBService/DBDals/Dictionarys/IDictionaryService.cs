using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.DBService.DBModels.Authoritys;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using ColposcopeManager.DBService.DBModels.User;
using DBBaseLibrary.DBAdapter;
using DBBaseLibrary.MappingUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBDals.Dictionarys
{
    public interface IDictionaryService
    {
        /// <summary>
        /// 查询检查术语字典项
        /// </summary>
        List<VisitDictionaryViewModel> GetVisitDictionary(int type = -1);
        /// <summary>
        /// 添加检查术语字典项
        /// </summary>
        VisitDictionaryModel AddVisitDictionary(VisitDictionaryModel model);
        /// <summary>
        /// 添加字典项
        /// </summary>
        DictionaryModel AddDictionary(DictionaryModel model);
        /// <summary>
        /// 修改对应字典项
        /// </summary>
        DictionaryModel UpdateDictionary(DictionaryModel model);
        /// <summary>
        /// 删除对应字典项
        /// </summary>
        bool DeleteDictionary(DictionaryModel model);
        /// <summary>
        /// 查询字典数据
        /// </summary>
        List<DictionaryModel> GetDictionaryList(int type);
        int GetDictionaryListTotal(int type);
        List<DictionaryViewModel> GetDictionaryList(int pageNumber, int pageSize, int type);
        List<SystemDictionaryModel> GetSystemDictionaries(int type);
        List<RoleDictionaryModel> GetRoleDictionaries(int role);
        List<UserAuthorityViewModel> GetUserAuthorities(int pageNumber, int pageSize);
        bool AddOrUpdateUserAuthority(string userName, int dictionaryId, int state);
        bool UserAuthorityState(string userName, string authorityName);
    }
    public class DictionaryService : IDictionaryService
    {
        private readonly string dbType = DBConnectUtil.DBType;
        private readonly string connectionString = DBConnectUtil.DBConnectionString;
        private string tableName = "user_info_dictionary";
        private readonly IUserSessionService _userSession;
        public DictionaryService(IUserSessionService userSession)
        {
            _userSession = userSession;
        }
        #region 术语字典
        public List<VisitDictionaryViewModel> GetVisitDictionary(int parentId = -1)
        {
            var whereSql = new List<string>() { $"State=1" };
            if (parentId != -1)
                whereSql.Add($"ParentId={parentId}");
            string sql = $"select * from user_info_visitdictionary ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, whereSql);
            List<VisitDictionaryViewModel> list = BuildDataSet.BuildGetList2(typeof(VisitDictionaryViewModel), ds).Cast<VisitDictionaryViewModel>().ToList();
            return list;
        }
        public VisitDictionaryModel AddVisitDictionary(VisitDictionaryModel model)
        {
            model.CreatorId = _userSession.CurrentUser.UserName;
            model.CreationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            int x = DBUtil.InsertObj(dbType, connectionString, model);
            if (x > 0)
            {
                return model;
            }
            else
            {
                return null;
            }
        }
        #endregion
        public DictionaryModel AddDictionary(DictionaryModel model)
        {
            model.CreatorId = _userSession.CurrentUser.UserName;
            model.CreationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            int x = DBUtil.InsertObj(dbType, connectionString, model);
            if (x > 0)
            {
                return model;
            }
            else
            {
                return null;
            }
        }
        public DictionaryModel UpdateDictionary(DictionaryModel model)
        {
            model.LastModifierId = _userSession.CurrentUser.UserName;
            model.LastModificationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string whereSql = $" where Id=\"{model.Id}\"";
            int x = DBUtil.UpdateObj(dbType, connectionString, model, whereSql);
            return model;
        }
        public bool DeleteDictionary(DictionaryModel model)
        {
            model.LastModifierId = _userSession.CurrentUser.UserName;
            model.LastModificationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string updateSql = @"State=@State,LastModifierId=@LastModifierId,LastModificationTime=@LastModificationTime";
            string sql = $"update {tableName} set {updateSql} where Id=\"{model.Id}\"";
            Dictionary<string, Object> keyValues = new Dictionary<string, object>();
            keyValues.Add("@State", model.State);
            keyValues.Add("@LastModifierId", model.LastModifierId);
            keyValues.Add("@LastModificationTime", model.LastModificationTime);
            int x = DBUtil.UpdateObj(dbType, connectionString, sql, keyValues);
            if (x > 0)
                return true;
            else
                return false;
        }
        public List<DictionaryModel> GetDictionaryList(int type = -1)
        {
            var whereSql = new List<string>() { $"State=1" };
            if (type != -1)
                whereSql.Add($"Type={type}");
            else
                whereSql.Add("Type>0");
            string sql = $"select * from {tableName} ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, whereSql);
            List<DictionaryModel> list = BuildDataSet.BuildGetList2(typeof(DictionaryModel), ds).Cast<DictionaryModel>().ToList();
            return list;
        }
        public int GetDictionaryListTotal(int type)
        {
            int total = 0;
            try
            {
                string whereSql = "";
                if (type > 0)
                    whereSql = $" and Type={type}";
                else
                    whereSql = $" and Type>0";
                string sql = $"select count(*) from {tableName} where State=1 {whereSql}";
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
        public List<DictionaryViewModel> GetDictionaryList(int pageNumber, int pageSize, int type)
        {
            int startNumber = (pageNumber - 1) * pageSize;
            int endNumber = pageNumber * pageSize;
            string whereSql = "";
            if (type > 0)
                whereSql = $" and a.Type={type}";
            else
                whereSql = $" and Type>0";
            string sql = $@"select a.*,u.Name DoctorName from {tableName} a inner join user_info_accounts u on a.CreatorId=u.UserName where a.State=1 {whereSql} order by a.CreationTime desc limit {pageSize} offset {startNumber}";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            List<DictionaryViewModel> list = BuildDataSet.BuildGetList2(typeof(DictionaryViewModel), ds).Cast<DictionaryViewModel>().ToList();
            return list;
        }
        public List<SystemDictionaryModel> GetSystemDictionaries(int type)
        {
            var whereSql = new List<string>() { $"State=1" };
            if (type != -1)
                whereSql.Add($"Type={type}");
            else
                whereSql.Add("Type>0");
            string sql = $"select * from system_dictionary ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, whereSql);
            List<SystemDictionaryModel> list = BuildDataSet.BuildGetList2(typeof(SystemDictionaryModel), ds).Cast<SystemDictionaryModel>().ToList();
            return list;
        }
        public List<RoleDictionaryModel> GetRoleDictionaries(int role)
        {
            string sql = $"select a.*,b.Alias from system_role_authority a inner join system_dictionary b on a.DictionatyId=b.Id and b.State=1 where a.State=1 and a.Role={role}";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            List<RoleDictionaryModel> list = BuildDataSet.BuildGetList2(typeof(RoleDictionaryModel), ds).Cast<RoleDictionaryModel>().ToList();
            return list;
        }
        public List<UserAuthorityViewModel> GetUserAuthorities(int pageNumber, int pageSize)
        {
            int startNumber = (pageNumber - 1) * pageSize;
            int endNumber = pageNumber * pageSize;
            string sql = $@"select 
    b.UserName,b.Role,b.Name,
    MAX(case when a.DictionatyId = 1 then 1 else 0 end) as AddUserAuthority,
    MAX(case when a.DictionatyId = 3 then 1 else 0 end) as DeleteUserAuthority,
    MAX(case when a.DictionatyId = 4 then 1 else 0 end) as AddPatientAuthority,
    MAX(case when a.DictionatyId = 5 then 1 else 0 end) as EditPatientAuthority,
    MAX(case when a.DictionatyId = 6 then 1 else 0 end) as DeletePatientAuthority,
    MAX(case when a.DictionatyId = 7 then 1 else 0 end) as AddCaseAuthority,
    MAX(case when a.DictionatyId = 8 then 1 else 0 end) as EditCaseAuthority,
    MAX(case when a.DictionatyId = 9 then 1 else 0 end) as DeleteCaseAuthority,
    MAX(case when a.DictionatyId = 10 then 1 else 0 end) as AddTermAuthority,
    MAX(case when a.DictionatyId = 11 then 1 else 0 end) as EditTermAuthority,
    MAX(case when a.DictionatyId = 12 then 1 else 0 end) as DeleteTermAuthority
from user_info_accounts b left join user_info_authority a on a.UserId=b.UserName and a.State=1 where b.Role=2
group by b.UserName,b.Role,b.Name order by b.UserName desc limit {pageSize} offset {startNumber}";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            List<UserAuthorityViewModel> list = BuildDataSet.BuildGetList2(typeof(UserAuthorityViewModel), ds).Cast<UserAuthorityViewModel>().ToList();
            return list;
        }
        public bool IsExit(string userName, int dictionaryId)
        {
            string sql = $"select * from user_info_authority where UserId=\"{userName}\" and DictionatyId={dictionaryId}";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            var list = (AccountModel)BuildDataSet.BuildGetObject2(typeof(AccountModel), ds);
            if (list != null && list.Id > 0)
            {
                return true;
            }
            else
                return false;
        }
        public bool UserAuthorityState(string userName, string authorityName)
        {
            if (_userSession.CurrentUser.Role == 1)
                return true;
            string sql = $"select a.* from user_info_authority a inner join system_dictionary b on a.DictionatyId=b.Id where a.UserId=\"{userName}\" and b.Alias=\"{authorityName}\"";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            var list = (UserAuthorityViewModel)BuildDataSet.BuildGetObject2(typeof(UserAuthorityViewModel), ds);
            if (list != null && list.Id > 0 && list.State > 0)
            {
                return true;
            }
            else
                return false;
        }
        public bool AddOrUpdateUserAuthority(string userName, int dictionaryId, int state)
        {
            if (IsExit(userName, dictionaryId))
            {
                string updateSql = $"update user_info_authority set State=@State,LastModifierId=@LastModifierId,LastModificationTime=@LastModificationTime where UserId=\"{userName}\" and DictionatyId={dictionaryId}";
                Dictionary<string, Object> keyValues = new Dictionary<string, object>();
                keyValues.Add("@LastModifierId", _userSession.CurrentUser.UserName);
                keyValues.Add("@LastModificationTime", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                keyValues.Add("@State", state);
                int x = DBUtil.UpdateObj(dbType, connectionString, updateSql, keyValues);
                if (x > 0)
                    return true;
            }
            else
            {
                UserAuthorityModel model = new UserAuthorityModel();
                model.UserId = userName;
                model.DictionatyId = dictionaryId;
                model.CreatorId = _userSession.CurrentUser.UserName;
                model.CreationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                int x = DBUtil.InsertObj(dbType, connectionString, model);
                if (x > 0)
                    return true;
            }
            return false;
        }
    }
}
