using System.Collections.Generic;

namespace Task_Arrays
{
    public static class ArrayTask5
    {
        public static int CountUniqueElements(int[] arr)
        {
            if (arr == null || arr.Length == 0) return 0;

            var freq = new Dictionary<int, int>();
            foreach (int x in arr)
            {
                int cnt;
                if (freq.TryGetValue(x, out cnt))
                    freq[x] = cnt + 1;
                else
                    freq[x] = 1;
            }

            int unique = 0;
            foreach (var count in freq.Values)
            {
                if (count == 1) unique++;
            }

            return unique;
        }
    }
}