using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.MappingUtils
{
    /// <summary>
    /// 注解解析
    /// </summary>
    public class ColumnAttributeAnalysis
    {
        /// <summary>
        /// 获取注解 column
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public static string GetAttributeValue(Type type, string propertyName)
        {
            //使用属性名获取属性对象
            var propertyInfo = type.GetProperty(propertyName);
            if (propertyInfo != null)
            {
                //获取属性注解
                var columnAttribute = (ColumnAttribute)Attribute.GetCustomAttribute(propertyInfo, typeof(ColumnAttribute));
                if (columnAttribute != null)
                {
                    return columnAttribute.Value;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 获取实体类的属性
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static List<PropertyEntity> GetPropertyEntityList(Type type)
        {
            List<PropertyEntity> list = new List<PropertyEntity>();
            PropertyInfo[] properties = type.GetProperties();
            // 遍历属性并输出属性名和值
            foreach (PropertyInfo property in properties)
            {
                string propertyName = property.Name;
                string columnName = GetAttributeValue(type, propertyName);
                Type propertyType = property.PropertyType;
                list.Add(new PropertyEntity() { propertyName = propertyName, attributeName = columnName, propertyType = propertyType });
            }
            return list;
        }
        public static string GetPropertyValue(object obj, string propertyName)
        {
            Type type = obj.GetType();
            PropertyInfo propertyInfo = type.GetProperty(propertyName);
            if (propertyInfo != null)
            {
                object objc = propertyInfo.GetValue(obj);
                if (null != objc)
                {
                    return objc.ToString();
                }
                else
                {
                    return "";
                }
            }
            else
            {
                return "";
            }
        }
        public static object GetPropertyValueObj(object obj, string propertyName)
        {
            Type type = obj.GetType();
            PropertyInfo propertyInfo = type.GetProperty(propertyName);
            if (propertyInfo != null)
            {
                object objc = propertyInfo.GetValue(obj);
                return objc;
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 根据dataRow生成对象
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="row"></param>
        /// <returns></returns>
        public static object BuildObject(Type type, DataRow row)
        {
            List<PropertyEntity> list = ColumnAttributeAnalysis.GetPropertyEntityList(type);
            object obj = Activator.CreateInstance(type);
            foreach (PropertyEntity item in list)
            {
                if (item.attributeName != null)
                    type.GetProperty(item.propertyName).SetValue(obj, Convert.ChangeType(row[item.attributeName] + "", item.propertyType));
            }
            return obj;
        }
        public static object BuildObject2(Type type, DataRow row)
        {
            List<PropertyEntity> list = ColumnAttributeAnalysis.GetPropertyEntityList(type);
            object obj = Activator.CreateInstance(type);
            try
            {
                foreach (DataColumn column in row.Table.Columns)
                {
                    PropertyInfo propertyInfo = type.GetProperty(column.ColumnName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                    if (propertyInfo != null && row[column.ColumnName] != DBNull.Value)
                    {
                        object dynmicValue;
                        //string value = dr[i] == null ? "" : dr[i].ToString();//根据属性类型动态转换属性的值
                        if (string.IsNullOrEmpty(row[column.ColumnName].ToString()))//空值
                            dynmicValue = propertyInfo.PropertyType.IsValueType ? Activator.CreateInstance(propertyInfo.PropertyType) : null;//值类型
                        else
                            dynmicValue = System.ComponentModel.TypeDescriptor.GetConverter(propertyInfo.PropertyType).ConvertFromString(row[column.ColumnName].ToString());//创建对象
                        propertyInfo.SetValue(obj, dynmicValue, null);
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return obj;
        }
        //public static object LodingEntity(object obj, DataRow row)
        //{
        //    Type type = obj.GetType();
        //    PropertyInfo[] properties = type.GetProperties();
        //    // 遍历属性并输出属性名和值
        //    foreach (PropertyInfo property in properties)
        //    {
        //        string propertyName = property.Name;
        //        string columnName = GetColumnAttributeValue(type, propertyName);
        //        if (!string.IsNullOrWhiteSpace(columnName) && row.Table.Columns.Contains(columnName))
        //        {
        //            Type propertyType = property.PropertyType;
        //            property.SetValue(obj, Convert.ChangeType(row[columnName] + "", propertyType));
        //        }
        //    }
        //    return obj;
        //}sss

        //foreach (DataRow row in dataSet.Tables[0].Rows)
        //    {

        //    }
    }
}