using System;
using System.Collections.Generic;

namespace Task_Arrays
{
    public static class ArrayTask4
    {
        public static int[] FindLongestIncreasingSubsequence(int[] arr)
        {
            if (arr == null || arr.Length == 0) return new int[0];

            int n = arr.Length;
            int[] dp = new int[n];
            int[] prev = new int[n];
            // Array.Fill не гарантированно доступен при таргете .NET Framework 4.7.2 в сочетании с C# 7.3,
            // поэтому инициализируем массивы стандартным циклом.
            for (int k = 0; k < n; k++)
            {
                dp[k] = 1;
                prev[k] = -1;
            }

            int maxLength = 1;
            int maxIndex = 0;

            for (int i = 1; i < n; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (arr[j] < arr[i] && dp[j] + 1 > dp[i])
                    {
                        dp[i] = dp[j] + 1;
                        prev[i] = j;
                    }
                }
                if (dp[i] > maxLength)
                {
                    maxLength = dp[i];
                    maxIndex = i;
                }
            }

            // Восстановление пути
            var lis = new List<int>();
            for (int idx = maxIndex; idx != -1; idx = prev[idx])
            {
                lis.Add(arr[idx]);
            }
            lis.Reverse();
            return lis.ToArray();
        }
    }
}