using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.MappingUtils
{
    /// <summary>
    /// 对象的属性和注解实体类
    /// </summary>
    public class PropertyEntity
    {
        /// <summary>
        /// 属性名称
        /// </summary>
        public string propertyName { set; get; }
        public string attributeName { set; get; }
        public Type propertyType { set; get; }
    }
}
