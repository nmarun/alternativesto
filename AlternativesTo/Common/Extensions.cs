using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlternativesTo.Common
{
    public static class Extensions
    {
        public static string ToProperCase(this string val)
        {
            return string.Format("{0}{1}", val[0].ToString().ToUpper(), val.Substring(1));
        }
    }
}
