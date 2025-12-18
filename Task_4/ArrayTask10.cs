using System.Collections.Generic;
using System.Linq;

namespace Task_Arrays
{
    public static class ArrayTask10
    {
        public static bool IsSet(int[] arr)
        {
            return arr.Length == arr.Distinct().Count();
        }

        // Вспомогательный метод для задачи 11
        public static int[] ToSet(int[] arr)
        {
            return arr.Distinct().OrderBy(x => x).ToArray();
        }
    }
}