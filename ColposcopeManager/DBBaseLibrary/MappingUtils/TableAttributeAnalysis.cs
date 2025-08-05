using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.MappingUtils
{
   public class TableAttributeAnalysis
    {
        /// <summary>
        /// 使用成员变量名获取成员变量值
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static string GetFieldValueAsString(object obj, string fieldName)
        {
            Type type = obj.GetType();
            FieldInfo fieldInfo = type.GetField(fieldName);
            TableAttribute tableAttribute = (TableAttribute)Attribute.GetCustomAttribute(type, typeof(TableAttribute));
            if (tableAttribute != null) 
            {
                if (string.IsNullOrEmpty(tableAttribute.tableName))
                {
                    return "";
                }
            }
            return tableAttribute.tableName;
        }
    }
}
