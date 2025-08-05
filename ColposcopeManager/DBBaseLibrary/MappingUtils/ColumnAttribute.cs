using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.MappingUtils
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ColumnAttribute : Attribute
    {
        public string Value { get; set; }

        public ColumnAttribute(string value)
        {
            Value = value;
        }

    }
}
