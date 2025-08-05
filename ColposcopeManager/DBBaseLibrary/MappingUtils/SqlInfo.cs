using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBBaseLibrary.MappingUtils
{
    public class SqlInfo
    {
        public string headSql { set; get; }
        public Dictionary<string, Object> dataMap { set; get; }
    }
}
