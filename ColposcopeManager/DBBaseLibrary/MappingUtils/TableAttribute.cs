using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.MappingUtils
{

    [AttributeUsage(AttributeTargets.Class|AttributeTargets.Property | AttributeTargets.Field)]
    public class TableAttribute : Attribute
    {
        public string tableName;

        public TableAttribute(string tableName)
        {
            this.tableName = tableName;
        }

        public override string ToString()
        {
            return tableName;
        }
    }

}
