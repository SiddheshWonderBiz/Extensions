using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extensions
{
    public static class AgeChecker
    {
        public static bool isEligible(this int n)
        {
            if ( n >= 18)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
