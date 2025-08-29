using ColposcopeManager.Core.Services;
using ColposcopeManager.DBService.DBModels.Patients;
using DBBaseLibrary.DBAdapter;
using DBBaseLibrary.MappingUtils;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBDals.Patients
{
    public interface IPatientService
    {
        string AddPatient(PatientModel userModel);
        string UpdatePatient(PatientModel userModel);
        string DeletePatient(PatientModel model);
        List<PatientModel> GetPatientAll();
        /// <summary>
        /// 根据过滤项获取对应的总数
        /// </summary>
        int GetPatientListTotal(string patientName, string doctorName);
        /// <summary>
        /// 分页获取对应数据
        /// </summary>
        List<PatientViewModel> GetPatientList(int pageNumber, int pageSize, string patientName, string doctorName);
    }
    public class PatientService : IPatientService
    {
        private readonly string dbType = DBConnectUtil.DBType;
        private readonly string connectionString = DBConnectUtil.DBConnectionString;
        private string tableName = "user_info_patients";
        private readonly IUserSessionService _userSession;
        public PatientService(IUserSessionService userSession)
        {
            _userSession = userSession;
        }
        public string AddPatient(PatientModel patientModel)
        {
            patientModel.CreatorId = _userSession.CurrentUser.UserName;
            patientModel.PatientNumber = Guid.NewGuid().ToString();
            patientModel.CreationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            int x = DBUtil.InsertObj(dbType, connectionString, patientModel);
            if (x > 0)
            {
                return "ok";
            }
            else
            {
                return "失败";
            }
        }
        public string UpdatePatient(PatientModel patientModel)
        {
            patientModel.LastModifierId = _userSession.CurrentUser.UserName;
            patientModel.LastModificationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string whereSql = $" where PhoneNumber=\"{patientModel.PhoneNumber}\"";
            int x = DBUtil.UpdateObj(dbType, connectionString, patientModel, whereSql);
            if (x > 0)
            {
                return "ok";
            }
            else
            {
                return "失败";
            }
        }
        public string DeletePatient(PatientModel model)
        {
            model.LastModifierId = _userSession.CurrentUser.UserName;
            model.LastModificationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string updateSql = @"State=@State";
            string sql = $"update {tableName} set {updateSql} where PhoneNumber=\"{model.PhoneNumber}\"";
            Dictionary<string, Object> keyValues = new Dictionary<string, object>();
            keyValues.Add("@State", model.State);
            keyValues.Add("@LastModifierId", model.LastModifierId);
            keyValues.Add("@LastModificationTime", model.LastModificationTime);
            int x = DBUtil.UpdateObj(dbType, connectionString, sql, keyValues);
            if (x > 0)
            {
                return "ok";
            }
            else
            {
                return "失败";
            }
        }
        public List<PatientModel> GetPatientAll()
        {
            string sql = $"select * from {tableName} ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"State=1" });
            List<PatientModel> list = BuildDataSet.BuildGetList2(typeof(PatientModel), ds).Cast<PatientModel>().ToList();
            return list;
        }
        public int GetPatientListTotal(string patientName, string doctorName)
        {
            int total = 0;
            try
            {
                string sql = "select count(*) from user_info_patients a inner join user_info_accounts u on a.CreatorId=u.UserName where a.State=1 {0}";
                string whereSql = "";
                if (!string.IsNullOrWhiteSpace(patientName))
                    whereSql += $"and a.Name like \"%{patientName}%\"";
                if (!string.IsNullOrWhiteSpace(doctorName))
                    whereSql += $"and u.Name like \"%{doctorName}%\"";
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
        public List<PatientViewModel> GetPatientList(int pageNumber, int pageSize, string patientName, string doctorName)
        {
            int startNumber = (pageNumber - 1) * pageSize;
            int endNumber = pageNumber * pageSize;
            string whereSql = "";
            if (!string.IsNullOrWhiteSpace(patientName))
                whereSql += $"and a.Name like \"%{patientName}%\"";
            if (!string.IsNullOrWhiteSpace(doctorName))
                whereSql += $"and u.Name like \"%{doctorName}%\"";
            string sql = $@"select a.*,u.Name DoctorName from user_info_patients a inner join user_info_accounts u on a.CreatorId=u.UserName where a.State=1 {whereSql} order by a.CreationTime desc limit {pageSize} offset {startNumber}";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            List<PatientViewModel> list = BuildDataSet.BuildGetList2(typeof(PatientViewModel), ds).Cast<PatientViewModel>().ToList();
            return list;
        }


    }
}
