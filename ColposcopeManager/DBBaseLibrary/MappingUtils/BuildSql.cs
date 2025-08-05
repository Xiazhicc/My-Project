using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.MappingUtils
{
    /// <summary>
    /// 生成sql
    /// </summary>
    public class BuildSql
    {
        /// <summary>
        /// 创建sql
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string  CreateInsertSql(Object obj) 
        {
            //根据注解获取表名
            var tableName = (TableAttribute)Attribute.GetCustomAttribute(obj.GetType(), typeof(TableAttribute));
            //使用注解获取成员变量名 和成员变量的注解名和成员变量的类型
            List<PropertyEntity> list = ColumnAttributeAnalysis.GetPropertyEntityList(obj.GetType());
            StringBuilder colunmStr = new StringBuilder();
            StringBuilder valueStr = new StringBuilder();
            //string result = string.Join(",", people.Select(p => p.Name));
            //循环所有成员变量
            foreach (var item in list)
            {
                string colunm = item.attributeName;
                //判断注解如果为空则跳过，如果注解不为空 那成员变量也不为空
                if (string.IsNullOrEmpty(colunm))
                {
                    continue;
                }
                //获取成员变量的值
                string value = ColumnAttributeAnalysis.GetPropertyValue(obj, item.propertyName);
                if (!string.IsNullOrEmpty(value))
                {
                    // value = value.Replace("");
                    Console.WriteLine(value);
                }
                colunmStr.Append(colunm+",");
                valueStr.Append($"\"{value}\",");
            }
            //如果注解字符串拼出的部分sql为空 那就返回null
            if (colunmStr.Length==0) 
            {
                return null;
            }
            string sql =  $"insert into {tableName} ({colunmStr.ToString().TrimEnd(',')}) values({valueStr.ToString().TrimEnd(',')})";
            return sql;
        }
    
        public static string CreateUpdateSql(Object obj)
        {
            //根据注解获取表名
            var tableName = (TableAttribute)Attribute.GetCustomAttribute(obj.GetType(), typeof(TableAttribute));
            //使用注解获取成员变量名 和成员变量的注解名和成员变量的类型
            List<PropertyEntity> list = ColumnAttributeAnalysis.GetPropertyEntityList(obj.GetType());
            //string result = string.Join(",", people.Select(p => p.Name));
            string sql = $"UPDATE  {tableName}  SET  ";
            string updateDataStr = "";
            //循环所有成员变量
            foreach (var item in list)
            {
                string colunm = item.attributeName;
                //判断注解如果为空则跳过，如果注解不为空 那成员变量也不为空
                if (string.IsNullOrEmpty(colunm))
                {
                    continue;
                }
                string value = ColumnAttributeAnalysis.GetPropertyValue(obj, item.propertyName);
                if (string.IsNullOrEmpty(value))
                {
                    continue;
                }
                else
                {
                    value = value.Replace("\"","\\\"");
                }
                updateDataStr += $"{colunm} = \"{value}\",";
            }
            //如果注解字符串拼出的部分sql为空 那就返回null
            if (updateDataStr.Length == 0)
            {
                return null;
            }
            sql+= updateDataStr.TrimEnd(',');
            return sql;
        }
        public static SqlInfo CreateUpdateSql(Object obj,string whereSql)
        {
            Dictionary<string, Object> dataMap = new Dictionary<string, Object>();
            //根据注解获取表名
            var tableName = (TableAttribute)Attribute.GetCustomAttribute(obj.GetType(), typeof(TableAttribute));
            //使用注解获取成员变量名 和成员变量的注解名和成员变量的类型
            List<PropertyEntity> list = ColumnAttributeAnalysis.GetPropertyEntityList(obj.GetType());
            //string result = string.Join(",", people.Select(p => p.Name));
            string sql = $"UPDATE  {tableName}  SET  ";
            string updateDataStr = "";
            //循环所有成员变量
            foreach (var item in list)
            {
                string colunm = item.attributeName;
                //判断注解如果为空则跳过，如果注解不为空 那成员变量也不为空
                if (string.IsNullOrEmpty(colunm))
                {
                    continue;
                }
                string value = ColumnAttributeAnalysis.GetPropertyValue(obj, item.propertyName);
                if (string.IsNullOrEmpty(value))
                {
                    continue;
                }
                updateDataStr += $"{colunm} = @{colunm},";
                dataMap.Add(colunm,value);
            }
            //如果注解字符串拼出的部分sql为空 那就返回null
            if (updateDataStr.Length == 0)
            {
                return null;
            }
            sql += updateDataStr.TrimEnd(',');

            return new SqlInfo() { headSql=sql+ whereSql, dataMap= dataMap };
        }
        public static SqlInfo CreateAddSql(Object obj)
        {
            Dictionary<string, Object> dataMap = new Dictionary<string, Object>();
            //根据注解获取表名
            var tableName = (TableAttribute)Attribute.GetCustomAttribute(obj.GetType(), typeof(TableAttribute));
            //使用注解获取成员变量名 和成员变量的注解名和成员变量的类型
            List<PropertyEntity> list = ColumnAttributeAnalysis.GetPropertyEntityList(obj.GetType());
            //string result = string.Join(",", people.Select(p => p.Name));
            string sql = $"insert into  {tableName} ( ";
            string addPropertyStr = "";
            string addValueStr = "";
            //循环所有成员变量
            foreach (var item in list)
            {
                string colunm = item.attributeName;
                //判断注解如果为空则跳过，如果注解不为空 那成员变量也不为空
                if (string.IsNullOrEmpty(colunm))
                {
                    continue;
                }
                object value = ColumnAttributeAnalysis.GetPropertyValueObj(obj, item.propertyName);
                
                addPropertyStr += $"{colunm},";
                addValueStr+= $"@{colunm},";
                dataMap.Add(colunm, value);
            }
            //如果注解字符串拼出的部分sql为空 那就返回null
            if (addPropertyStr.Length == 0)
            {
                return null;
            }
            sql += addPropertyStr.TrimEnd(',');
            sql += " ) VALUES ( ";
            sql += addValueStr.TrimEnd(',');
            sql += ")";

            return new SqlInfo() { headSql = sql, dataMap = dataMap };
        }
    }
}
