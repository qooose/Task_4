using System;
using System.Linq;

namespace Task_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Пример массива для демонстрации
            int[] arr1 = { 1, 2, 3, 4, 5 };
            int[] arr2 = { 5, 4, 3, 2, 1 };
            int[] arr3 = { 1, 3, 2, 4, 5, 6, 7 };
            int[] arr4 = { 1, 2, 1, 3, 2, 4, 5 };
            int[] arr5 = { 10, 9, 8, 12, 11, 7, 6, 5, 4, 3 };
            int[] arr6 = { 1, 2, 3, 4, 3, 2, 1 };
            int[] setA = { 3, 1, 4, 1, 5 };
            int[] setB = { 5, 4, 3, 1 };

            Console.WriteLine("=== Задача 1: Возрастающая последовательность? ===");
            Console.WriteLine($"[{string.Join(", ", arr1)}] → {ArrayTask1.IsStrictlyIncreasing(arr1)}");
            Console.WriteLine($"[{string.Join(", ", arr2)}] → {ArrayTask1.IsStrictlyIncreasing(arr2)}");

            Console.WriteLine("\n=== Задача 2: Макс. непрерывная возрастающая подпоследовательность ===");
            var seq2 = ArrayTask2.FindLongestIncreasingSubarray(arr3);
            Console.WriteLine($"Из {string.Join(", ", arr3)} → [{string.Join(", ", seq2)}] (длина {seq2.Length})");

            Console.WriteLine("\n=== Задача 3: Макс. симметричная подпоследовательность (подмассив-палиндром) ===");
            var palin = ArrayTask3.FindLongestPalindromicSubarray(arr6);
            Console.WriteLine($"Из {string.Join(", ", arr6)} → [{string.Join(", ", palin)}] (длина {palin.Length})");

            Console.WriteLine("\n=== Задача 4: Макс. возрастающая подпоследовательность (не обязательно подряд) ===");
            var lis = ArrayTask4.FindLongestIncreasingSubsequence(arr3);
            Console.WriteLine($"Из {string.Join(", ", arr3)} → [{string.Join(", ", lis)}] (длина {lis.Length})");

            Console.WriteLine("\n=== Задача 5: Кол-во элементов, встречающихся ровно 1 раз ===");
            Console.WriteLine($"[{string.Join(", ", arr4)}] → {ArrayTask5.CountUniqueElements(arr4)}");

            Console.WriteLine("\n=== Задача 6: Элемент с максимальной частотой ===");
            Console.WriteLine($"[{string.Join(", ", arr4)}] → {ArrayTask6.MostFrequentElement(arr4)}");

            Console.WriteLine("\n=== Задача 7: Кол-во различных элементов ===");
            Console.WriteLine($"[{string.Join(", ", arr4)}] → {ArrayTask7.CountDistinctElements(arr4)}");

            Console.WriteLine("\n=== Задача 8: 4 лучших спортсмена (минимальное время = лучше) ===");
            var top4 = ArrayTask8.GetTop4Runners(arr5);
            Console.WriteLine($"Времена: {string.Join(", ", arr5)} → Топ-4: {string.Join(", ", top4)}");

            Console.WriteLine("\n=== Задача 9: Сколько элементов arr1 есть в arr2? ===");
            Console.WriteLine($"arr1: {string.Join(", ", arr1)}, arr2: {string.Join(", ", arr2)} → {ArrayTask9.CountCommonElements(arr1, arr2)}");

            Console.WriteLine("\n=== Задача 10: Является ли массив множеством (все уникальны)? ===");
            Console.WriteLine($"[{string.Join(", ", arr1)}] → {ArrayTask10.IsSet(arr1)}");
            Console.WriteLine($"[{string.Join(", ", arr4)}] → {ArrayTask10.IsSet(arr4)}");

            Console.WriteLine("\n=== Задача 11: Равны ли множества? ===");
            Console.WriteLine($"setA: {string.Join(", ", setA)} → уникальные: {string.Join(", ", ArrayTask10.ToSet(setA))}");
            Console.WriteLine($"setB: {string.Join(", ", setB)} → уникальные: {string.Join(", ", ArrayTask10.ToSet(setB))}");
            Console.WriteLine($"Равны? → {ArrayTask11.AreSetsEqual(setA, setB)}");

            Console.ReadKey();
        }
    }
}