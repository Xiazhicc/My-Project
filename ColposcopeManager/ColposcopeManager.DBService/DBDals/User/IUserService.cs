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
        UserModel AddUser(UserModel userModel);
        List<UserModel> GetUserList();
        Task<UserModel> Login(UserModel userModel);
        UserModel GetUserModel(UserModel userModel);
        UserModel UpdateUser(UserModel user);
        string UpdateUserPassword(string username, string password);
    }
    public class UserService : IUserService
    {
        private readonly string dbType = DBConnectUtil.DBType;
        private readonly string connectionString = DBConnectUtil.DBConnectionString;
        private string tableName = "user_info_accounts";

        public UserModel AddUser(UserModel userModel)
        {
            userModel.CreationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            int x = DBUtil.InsertObj(dbType, connectionString, userModel);
            if (x > 0)
            {
                return userModel;
            }
            else
            {
                return null;
            }
        }

        public List<UserModel> GetUserList()
        {
            string sql = $"select * from {tableName} ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"Role=\"2\"", $"State=1" });
            List<UserModel> list = BuildDataSet.BuildGetList(typeof(UserModel), ds).Cast<UserModel>().ToList();
            return list;
        }

        public UserModel GetUserModel(UserModel userModel)
        {
            string sql = $"select * from {tableName} ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"UserName=\"{userModel.UserName}\"", $"State=1" });
            userModel = (UserModel)BuildDataSet.BuildGetObject(userModel.GetType(), ds);
            return userModel;
        }

        public Task<UserModel> Login(UserModel model)
        {
            string sql = $"select * from {tableName} ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"UserName=\"{model.UserName}\"", $"Password=\"{model.Password}\"", $"State=1" });
            model = (UserModel)BuildDataSet.BuildGetObject2(model.GetType(), ds);
            return Task.FromResult(model);
        }

        public UserModel UpdateUser(UserModel user)
        {
            string whereSql = $" where Id=\"{user.Id}\"";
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
    }
}
