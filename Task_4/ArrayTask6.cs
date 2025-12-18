using System;
using System.Collections.Generic;

namespace Task_Arrays
{
    public static class ArrayTask6
    {
        public static int MostFrequentElement(int[] arr)
        {
            if (arr == null || arr.Length == 0) throw new ArgumentException("Массив пуст");

            var freq = new Dictionary<int, int>();
            foreach (int x in arr)
            {
                int cnt;
                if (freq.TryGetValue(x, out cnt))
                    freq[x] = cnt + 1;
                else
                    freq[x] = 1;
            }

            int bestKey = int.MaxValue;
            int bestCount = -1;
            foreach (var kvp in freq)
            {
                int key = kvp.Key;
                int count = kvp.Value;
                if (count > bestCount || (count == bestCount && key < bestKey))
                {
                    bestCount = count;
                    bestKey = key;
                }
            }

            return bestKey;
        }
    }
}