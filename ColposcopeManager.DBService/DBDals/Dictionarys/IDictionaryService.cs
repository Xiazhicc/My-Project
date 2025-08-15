using ColposcopeManager.Core.Services;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using DBBaseLibrary.DBAdapter;
using DBBaseLibrary.MappingUtils;
using System;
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
    }
}
