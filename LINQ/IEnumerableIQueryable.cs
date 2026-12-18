using LINQ.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    internal class IEnumerableIQueryable
    {
        internal static IEnumerable<int> IEnumerableExample()
        {
            IEnumerable<int> arr = new int[] { 1, 2, 3, 4, 5 };
            return arr.Where(x => x > 3);
        }


        static void IQueryableExample()
        {
            //IQueryable<int[]> arr = new int[] { 1, 2, 3, 4, 5 };

            //arr.Where(x => x > 3).ToList();

            //return arr

        }
    }
}
