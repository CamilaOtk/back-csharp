using System;
using System.Collections.Generic;
using System.Text;

namespace Example.Infrastructure.Helper
{
    public static class StringHelper
    {
        public static bool IsNotEmpytOrNull(string[] strs)
        {

            foreach (string str in strs)
            {
                if (string.IsNullOrEmpty(str))
                    return false;
            }
            return true;
        }
    }
}
