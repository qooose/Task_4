using System;

namespace Task_Arrays
{
    public static class ArrayTask3
    {
        public static int[] FindLongestPalindromicSubarray(int[] arr)
        {
            if (arr == null || arr.Length == 0) return new int[0];
            if (arr.Length == 1) return new int[] { arr[0] };

            int bestStart = 0, bestLen = 1;

            // Проверяем все центры
            for (int i = 0; i < arr.Length; i++)
            {
                // Нечётная длина (центр — элемент)
                int left = i, right = i;
                while (left >= 0 && right < arr.Length && arr[left] == arr[right])
                {
                    int len = right - left + 1;
                    if (len > bestLen)
                    {
                        bestLen = len;
                        bestStart = left;
                    }
                    left--;
                    right++;
                }

                // Чётная длина (центр — между i и i+1)
                left = i;
                right = i + 1;
                while (left >= 0 && right < arr.Length && arr[left] == arr[right])
                {
                    int len = right - left + 1;
                    if (len > bestLen)
                    {
                        bestLen = len;
                        bestStart = left;
                    }
                    left--;
                    right++;
                }
            }

            var result = new int[bestLen];
            Array.Copy(arr, bestStart, result, 0, bestLen);
            return result;
        }
    }
}