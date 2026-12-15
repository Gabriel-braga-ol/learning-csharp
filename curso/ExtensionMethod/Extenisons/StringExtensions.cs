using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.ExtensionMethod.Extenisons
{
    static class StringExtensions
    {
        public static string Cut(this string thisObj, int length)
        {
            if (thisObj.Length <= length)
            {
                return thisObj;
            }
            else
            {
                return thisObj.Substring(0, length) + "...";
            }
        }
    }
}
