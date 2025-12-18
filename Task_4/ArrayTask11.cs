using System.Linq;

namespace Task_Arrays
{
    public static class ArrayTask11
    {
        public static bool AreSetsEqual(int[] arr1, int[] arr2)
        {
            var set1 = arr1.Distinct().OrderBy(x => x).ToArray();
            var set2 = arr2.Distinct().OrderBy(x => x).ToArray();
            return set1.SequenceEqual(set2);
        }
    }
}