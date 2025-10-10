using ColposcopeManager.DBService.DBModels.Case;
using DBBaseLibrary.DBAdapter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBDals.Case
{
    
    public interface IVisitImagesService
    {
        VisitImagesModel AddVisitImages(VisitImagesModel model);

    }
    public class VisitImagesService : IVisitImagesService
    {
        private readonly string dbType = DBConnectUtil.DBType;
        private readonly string connectionString = DBConnectUtil.DBConnectionString;
        public VisitImagesModel AddVisitImages(VisitImagesModel model)
        {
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

    }
}
