using System.Linq;

namespace Task_Arrays
{
    public static class ArrayTask8
    {
        public static int[] GetTop4Runners(int[] times)
        {
            return times.OrderBy(t => t).Take(4).ToArray();
        }
    }
}