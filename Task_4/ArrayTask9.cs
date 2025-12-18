using System.Collections.Generic;
using System.Linq;

namespace Task_Arrays
{
    public static class ArrayTask9
    {
        public static int CountCommonElements(int[] arr1, int[] arr2)
        {
            var set2 = new HashSet<int>(arr2);
            var set1 = new HashSet<int>(arr1);
            return set1.Intersect(set2).Count();
        }
    }
}