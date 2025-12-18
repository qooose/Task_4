using System.Linq;

namespace Task_Arrays
{
    public static class ArrayTask7
    {
        public static int CountDistinctElements(int[] arr)
        {
            return arr.Distinct().Count();
        }
    }
}