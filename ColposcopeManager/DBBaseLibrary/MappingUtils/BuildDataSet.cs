using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.MappingUtils
{
    /// <summary>
    /// 
    /// </summary>
    public class BuildDataSet
    {
        /// <summary>
        /// 映射为一个list
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dataSet"></param>
        /// <returns></returns>
        public static List<object> BuildGetList(Type type, DataSet dataSet)
        {
            List<object> list = new List<object>();
            if (null != dataSet && null != dataSet.Tables && dataSet.Tables.Count > 0 && dataSet.Tables[0] != null)
            {
                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    object obj = ColumnAttributeAnalysis.BuildObject(type, row);
                    list.Add(obj);
                }
            }
            return list;
        }
        /// <summary>
        /// 映射为一个list
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dataSet"></param>
        /// <returns></returns>
        public static List<object> BuildGetList2(Type type, DataSet dataSet)
        {
            List<object> list = new List<object>();
            if (null != dataSet && null != dataSet.Tables && dataSet.Tables.Count > 0 && dataSet.Tables[0] != null)
            {
                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    object obj = ColumnAttributeAnalysis.BuildObject2(type, row);
                    list.Add(obj);
                }
            }
            return list;
        }
        /// <summary>
        /// 映射为一个对象
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dataSet"></param>
        /// <returns></returns>
        public static object BuildGetObject(Type type, DataSet dataSet)
        {
            List<object> list = new List<object>();
            if (null != dataSet && null != dataSet.Tables && dataSet.Tables.Count > 0 && dataSet.Tables[0] != null && dataSet.Tables[0].Rows.Count > 0)
            {
                return ColumnAttributeAnalysis.BuildObject(type, dataSet.Tables[0].Rows[0]);
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 映射为一个对象
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dataSet"></param>
        /// <returns></returns>
        public static object BuildGetObject2(Type type, DataSet dataSet)
        {
            List<object> list = new List<object>();
            if (null != dataSet && null != dataSet.Tables && dataSet.Tables.Count > 0 && dataSet.Tables[0] != null && dataSet.Tables[0].Rows.Count > 0)
            {
                return ColumnAttributeAnalysis.BuildObject2(type, dataSet.Tables[0].Rows[0]);
            }
            else
            {
                return null;
            }
        }
    }
}
