namespace Task_Arrays
{
    public static class ArrayTask1
    {
        public static bool IsStrictlyIncreasing(int[] arr)
        {
            if (arr == null || arr.Length <= 1) return true;
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] <= arr[i - 1]) return false;
            }
            return true;
        }
    }
}