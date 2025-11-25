using ColposcopeManager.Core.Services;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.DBService.DBModels.User;
using DBBaseLibrary.DBAdapter;
using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBDals.Case
{
    public interface ICaseService
    {
        bool IsExit(string keyName, string keyValue);
        string AddPatientCase(CaseModel model);
        string UpdateCase(CaseModel model);
        string DeleteCase(CaseModel model);
        /// <summary>
        /// 根据过滤项获取对应的总数
        /// </summary>
        int GetCaseListTotal(string startTime, string endTime, int visitType, string patientName = null, string doctorName = null, string inspection = null);
        /// <summary>
        /// 分页获取对应数据
        /// </summary>
        List<CaseViewModel> GetCaseList(int pageNumber, int pageSize, string startTime, string endTime, int visitType, string patientName = null, string doctorName = null, string inspection = null);
        PatientModel GetPatient(string patientId);
        CaseViewModel GetCaseModel(string caseId);
        CaseViewModel GetPatientCaseModel(string patientId);
        /// <summary>
        /// 获取检查拍摄的图片集
        /// </summary>
        List<VisitImagesViewModel> GetVisitImages(string visitId);
        bool DeleteVisitImage(VisitImagesModel model);
        VisitResultModel AddVisitResult(VisitResultModel model);
        VisitResultModel UpdateVisitResult(VisitResultModel model);
        VisitResultModel GetVisitResult(string visitId);
    }
    public class CaseService : ICaseService
    {
        private readonly string dbType = DBConnectUtil.DBType;
        private readonly string connectionString = DBConnectUtil.DBConnectionString;
        private string tableName = "user_info_cases";
        private readonly IUserSessionService _userSession;

        public CaseService(IUserSessionService userSession)
        {
            _userSession = userSession;
        }
        public bool IsExit(string keyName, string keyValue)
        {
            string sql = $"select * from {tableName} ";
            List<string> queryList = new List<string> { $"{keyName}=\"{keyValue}\"" };
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, queryList);
            var list = (CaseModel)BuildDataSet.BuildGetObject2(typeof(CaseModel), ds);
            if (list != null && list.Id > 0)
            {
                return true;
            }
            else
                return false;
        }
        public string AddPatientCase(CaseModel model)
        {
            model.DoctorId = _userSession.CurrentUser.UserName;
            model.CreationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            int x = DBUtil.InsertObj(dbType, connectionString, model);
            if (x > 0)
            {
                return "ok";
            }
            else
            {
                return "失败";
            }
        }
        public string UpdateCase(CaseModel model)
        {
            model.LastModifierId = _userSession.CurrentUser.UserName;
            model.LastModificationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string whereSql = $" where VisitNumber=\"{model.VisitNumber}\"";
            int x = DBUtil.UpdateObj(dbType, connectionString, model, whereSql);
            if (x > 0)
            {
                return "ok";
            }
            else
            {
                return "失败";
            }
        }
        public string DeleteCase(CaseModel model)
        {
            model.LastModifierId = _userSession.CurrentUser.UserName;
            model.LastModificationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string updateSql = @"State=@State,LastModifierId=@LastModifierId,LastModificationTime=@LastModificationTime";
            string sql = $"update {tableName} set {updateSql} where VisitNumber=\"{model.VisitNumber}\"";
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
        public int GetCaseListTotal(string startTime, string endTime, int visitType, string patientName = null, string doctorName = null, string inspection = null)
        {
            int total = 0;
            try
            {
                string whereSql = "";
                if (!string.IsNullOrWhiteSpace(startTime))
                {
                    if (startTime == endTime)
                    {
                        whereSql += $"and a.VisitDate=\"{startTime}\"";
                    }
                    else
                        whereSql += $"and a.VisitDate>=\"{startTime}\" and a.VisitDate<=\"{endTime}\"";
                }
                if (visitType > 0)
                {
                    whereSql += $"and a.VisitType={visitType}";
                }
                if (!string.IsNullOrWhiteSpace(patientName))
                    whereSql += $"and p.Name like \"%{patientName}%\"";
                if (!string.IsNullOrWhiteSpace(doctorName))
                    whereSql += $"and u.Name like \"%{doctorName}%\"";
                if (!string.IsNullOrWhiteSpace(inspection))
                    whereSql += $"and vr.InspectionBodyPart like \"%{inspection}%\"";
                string sql = $@"select count(*) from user_info_cases a inner join user_info_patients p on a.PatientNumber=p.PatientNumber inner join user_info_accounts u on a.DoctorId=u.UserName 
                left join user_info_visitresult vr on a.VisitNumber=vr.VisitNumber where a.State=1 {whereSql}";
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
        public List<CaseViewModel> GetCaseList(int pageNumber, int pageSize, string startTime, string endTime, int visitType, string patientName = null, string doctorName = null, string inspection = null)
        {
            int startNumber = (pageNumber - 1) * pageSize;
            int endNumber = pageNumber * pageSize;
            string whereSql = "";
            if (!string.IsNullOrWhiteSpace(startTime))
            {
                if (startTime == endTime)
                {
                    whereSql += $"and a.VisitDate=\"{startTime}\"";
                }
                else
                    whereSql += $"and a.VisitDate>=\"{startTime}\" and a.VisitDate<=\"{endTime}\"";
            }
            if (visitType > 0)
            {
                whereSql += $"and a.VisitType={visitType}";
            }
            if (!string.IsNullOrWhiteSpace(patientName))
                whereSql += $"and p.Name like \"%{patientName}%\"";
            if (!string.IsNullOrWhiteSpace(doctorName))
                whereSql += $"and u.Name like \"%{doctorName}%\"";
            if (!string.IsNullOrWhiteSpace(inspection))
                whereSql += $"and vr.InspectionBodyPart like \"%{inspection}%\"";
            string sql = $@"select a.*,p.Name PatientName,u.Name DoctorName,vr.InspectionBodyPart,vr.Diagnosis from user_info_cases a inner join user_info_patients p on a.PatientNumber=p.PatientNumber 
            inner join user_info_accounts u on a.DoctorId=u.UserName 
            left join user_info_visitresult vr on a.VisitNumber=vr.VisitNumber where a.State=1 {whereSql} order by a.CreationTime desc limit {pageSize} offset {startNumber}";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, null);
            List<CaseViewModel> list = BuildDataSet.BuildGetList2(typeof(CaseViewModel), ds).Cast<CaseViewModel>().ToList();
            return list;
        }
        public PatientModel GetPatient(string patientId)
        {
            string sql = $"select * from user_info_patients";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"State=1", $"PatientNumber=\"{patientId}\"" });
            PatientModel patient = (PatientModel)BuildDataSet.BuildGetObject2(typeof(PatientModel), ds);
            return patient;
        }
        public CaseViewModel GetCaseModel(string visitId)
        {
            string sql = $"select a.*,p.Name PatientName,u.Name DoctorName from user_info_cases a inner join user_info_patients p on a.PatientNumber=p.PatientNumber inner join user_info_accounts u on a.DoctorId=u.UserName";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"a.State=1", $"a.VisitNumber=\"{visitId}\"" });
            CaseViewModel caseModel = (CaseViewModel)BuildDataSet.BuildGetObject2(typeof(CaseViewModel), ds);
            return caseModel;
        }
        public CaseViewModel GetPatientCaseModel(string patientId)
        {
            string sql = $"select a.*,u.Name DoctorName from user_info_cases a inner join user_info_accounts u on a.DoctorId=u.UserName";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"a.State=1", $"a.PatientNumber=\"{patientId}\"" });
            List<CaseViewModel> list = BuildDataSet.BuildGetList2(typeof(CaseViewModel), ds).Cast<CaseViewModel>().ToList();
            if (list != null && list.Count > 0)
                return list.Last();
            else
                return new CaseViewModel();

        }

        public List<VisitImagesViewModel> GetVisitImages(string visitId)
        {
            string sql = $"select * from user_info_visitimages ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"State=1", $"VisitNumber=\"{visitId}\"" });
            List<VisitImagesViewModel> list = BuildDataSet.BuildGetList2(typeof(VisitImagesViewModel), ds).Cast<VisitImagesViewModel>().ToList();
            return list;
        }
        public bool DeleteVisitImage(VisitImagesModel model)
        {
            model.LastModificationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string updateSql = @"State=@State,LastModifierId=@LastModifierId,LastModificationTime=@LastModificationTime";
            string sql = $"update user_info_visitimages set {updateSql} where Id={model.Id}";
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

        #region 检查结果
        public VisitResultModel AddVisitResult(VisitResultModel model)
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
        public VisitResultModel UpdateVisitResult(VisitResultModel model)
        {
            model.LastModifierId = _userSession.CurrentUser.UserName;
            model.LastModificationTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string whereSql = $" where Id=\"{model.Id}\"";
            int x = DBUtil.UpdateObj(dbType, connectionString, model, whereSql);
            return model;
        }
        public VisitResultModel GetVisitResult(string visitId)
        {
            string sql = $"select * from user_info_visitresult";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"State=1", $"VisitNumber=\"{visitId}\"" });
            VisitResultModel caseModel = (VisitResultModel)BuildDataSet.BuildGetObject2(typeof(VisitResultModel), ds);
            return caseModel;
        }
        #endregion

        //public bool UpdateTestResult(CaseModel model)
        //{
        //    string updateSql = @"TestQuestionType1_Time=@TestQuestionType1_Time,TestQuestionType2_Time=@TestQuestionType2_Time,
        //        TestQuestionType3_Time=@TestQuestionType3_Time,TestQuestionType4_Time=@TestQuestionType4_Time,TestQuestionType5_Time=@TestQuestionType5_Time,
        //        TestQuestionType6_Time=@TestQuestionType6_Time,TestQuestionTotal_Time=@TestQuestionTotal_Time,Semanticdisturbscore=@Semanticdisturbscore,Sounddisturbscore=@Sounddisturbscore,
        //        Shapedisturbscore=@Shapedisturbscore,Otherdisturbscore=@Otherdisturbscore,ErrorTotal=@ErrorTotal";
        //    string sql = $"update patient_testresults set {updateSql} where DiagnosisNumber=\"{model.DiagnosisNumber}\"";
        //    Dictionary<string, Object> keyValues = new Dictionary<string, object>();
        //    keyValues.Add("@TestQuestionType1_Time", model.TestQuestionType1_Time);
        //    keyValues.Add("@TestQuestionType2_Time", model.TestQuestionType2_Time);
        //    keyValues.Add("@TestQuestionType3_Time", model.TestQuestionType3_Time);
        //    keyValues.Add("@TestQuestionType4_Time", model.TestQuestionType4_Time);
        //    keyValues.Add("@TestQuestionType5_Time", model.TestQuestionType5_Time);
        //    keyValues.Add("@TestQuestionType6_Time", model.TestQuestionType6_Time);
        //    keyValues.Add("@TestQuestionTotal_Time", model.TestQuestionTotal_Time);
        //    keyValues.Add("@Semanticdisturbscore", model.Semanticdisturbscore);
        //    keyValues.Add("@Sounddisturbscore", model.Sounddisturbscore);
        //    keyValues.Add("@Shapedisturbscore", model.Shapedisturbscore);
        //    keyValues.Add("@Otherdisturbscore", model.Otherdisturbscore);
        //    keyValues.Add("@ErrorTotal", model.ErrorTotal);
        //    int x = DBUtil.UpdateObj(dbType, connectionString, sql, keyValues);
        //    if (x > 0)
        //        return true;
        //    else
        //        return false;
        //}
    }
}
