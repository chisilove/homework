using System;
using System.Collections.Generic;
using System.Linq;

class ArrayFilter
{
    static void Main()
    {

        int[] originalArray = { 1, 2, 6, -1, 88, 7, 6 };
        int[] filterArray = { 6, 88, 7 };

        Console.WriteLine("оригінальний масив: " + string.Join(" ", originalArray));
        Console.WriteLine("масив для фільтрації: " + string.Join(" ", filterArray));

        int[] result = FilterArray(originalArray, filterArray);

        Console.WriteLine("результат: " + string.Join(" ", result));

        Console.WriteLine("\nнатисніть будь-яку клавішу для виходу");
        Console.ReadKey();
    }

    public static int[] FilterArray(int[] originalArray, int[] filterArray)
    {
        if (originalArray == null) return new int[0];
        if (filterArray == null || filterArray.Length == 0) return originalArray;

        HashSet<int> filterSet = new HashSet<int>(filterArray);

        List<int> resultList = new List<int>();

        foreach (int item in originalArray)
        {
            if (!filterSet.Contains(item))
            {
                resultList.Add(item);
            }
        }

        return resultList.ToArray();
    }
}