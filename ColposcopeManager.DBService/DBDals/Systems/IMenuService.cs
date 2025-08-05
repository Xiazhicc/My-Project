using ColposcopeManager.DBService.DBModels.Systems;
using DBBaseLibrary.DBAdapter;
using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBDals.Systems
{
    public interface IMenuService
    {
        List<RegionalModel> GetRegionals();
        List<SystemMenuModel> GetMenuList(long role);
    }
    public class MenuService : IMenuService
    {
        private readonly string dbType = DBConnectUtil.DBType;
        private readonly string connectionString = DBConnectUtil.DBConnectionString;
        public List<RegionalModel> GetRegionals()
        {
            string sql = $"select * from system_regional";
            List<string> sqwhere = new List<string>() { $"State=1" };
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, sqwhere);
            List<RegionalModel> list = BuildDataSet.BuildGetList2(typeof(RegionalModel), ds).Cast<RegionalModel>().ToList();
            return list;
        }
        public List<SystemMenuModel> GetMenuList(long role)
        {
            string tableName = "system_menus";
            string sql = $"select * from {tableName}";
            List<string> sqwhere = new List<string>() { $"State=1" };
            if (role != 1)
            {
                sql = $"select * from system_menus where ParentCode=\"0\" union all select a.* from {tableName} a inner join system_rolemenus b on a.MenuCode=b.MenuCode ";
                sqwhere = new List<string>() { $"b.Role={role}", $"a.State=1", $"b.State=1" };
            }
            DataSet ds = DatabaseAdapter.QueryWithConditions(dbType, connectionString, ref sql, sqwhere);
            List<SystemMenuModel> list = BuildDataSet.BuildGetList2(typeof(SystemMenuModel), ds).Cast<SystemMenuModel>().ToList();
            return list;
        }

    }
}
