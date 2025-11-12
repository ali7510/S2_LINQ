using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_Linq
{
    internal class StringCustomComparer : IComparer<char>
    {
        //public int Compare(string? x, string? y)
        //{
        //    if(x == null && y == null) return 0;
        //    if(x== null || y == null) return -1;
        //    return x.CompareTo(y);
        //}
        public int Compare(char x, char y)
        {
            if (x == null && y == null) return 0;
            if (x == null || y == null) return -1;
            return x.CompareTo(y);
        }
    }
}
