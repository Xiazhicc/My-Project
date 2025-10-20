using ColposcopeManager.Core.Services;
using ColposcopeManager.DBService.DBModels.Case;
using DBBaseLibrary.DBAdapter;
using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBDals.Case
{

    public interface IVisitImagesService
    {
        VisitImagesModel AddVisitImages(VisitImagesModel model);
        /// <summary>
        /// 获取检查拍摄的图片集
        /// </summary>
        List<VisitImagesViewModel> GetVisitImages(string visitId);
        bool DeleteVisitImage(VisitImagesModel model);
    }
    public class VisitImagesService : IVisitImagesService
    {
        private readonly string dbType = DBConnectUtil.DBType;
        private readonly string connectionString = DBConnectUtil.DBConnectionString;
        private readonly IUserSessionService _userSession;

        public VisitImagesService(IUserSessionService userSession)
        {
            _userSession = userSession;
        }
        public VisitImagesModel AddVisitImages(VisitImagesModel model)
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
        public bool DeleteVisitImage(VisitImagesModel model)
        {
            model.LastModifierId = _userSession.CurrentUser.UserName;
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
        public List<VisitImagesViewModel> GetVisitImages(string visitId)
        {
            string sql = $"select * from user_info_visitimages ";
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, new List<string>() { $"State=1", $"VisitNumber=\"{visitId}\"" });
            List<VisitImagesViewModel> list = BuildDataSet.BuildGetList2(typeof(VisitImagesViewModel), ds).Cast<VisitImagesViewModel>().ToList();
            return list;
        }
    }
}
