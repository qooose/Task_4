using System;

namespace Task_Arrays
{
    public static class ArrayTask2
    {
        public static int[] FindLongestIncreasingSubarray(int[] arr)
        {
            if (arr == null || arr.Length == 0) return new int[0];

            int n = arr.Length;
            int maxStart = 0, maxLen = 1;
            int currentStart = 0, currentLen = 1;

            for (int i = 1; i < n; i++)
            {
                if (arr[i] > arr[i - 1])
                {
                    currentLen++;
                }
                else
                {
                    if (currentLen > maxLen)
                    {
                        maxLen = currentLen;
                        maxStart = currentStart;
                    }
                    currentStart = i;
                    currentLen = 1;
                }
            }

            if (currentLen > maxLen)
            {
                maxLen = currentLen;
                maxStart = currentStart;
            }

            var result = new int[maxLen];
            Array.Copy(arr, maxStart, result, 0, maxLen);
            return result;
        }
    }
}