using System;

class Program
{
    static void Main()
    {
        const int N = 5;
        int[,] arr = new int[N, N];
        Random rnd = new Random();

        Console.WriteLine("згенерований масив:");
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                arr[i, j] = rnd.Next(-100, 101); 
                Console.Write($"{arr[i, j],4} ");
            }
            Console.WriteLine();
        }

        int minVal = int.MaxValue;
        int maxVal = int.MinValue;
        int minLinearIdx = -1;
        int maxLinearIdx = -1;

        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                int current = arr[i, j];
                int linearIdx = i * N + j; 

                if (current < minVal)
                {
                    minVal = current;
                    minLinearIdx = linearIdx;
                }

                if (current > maxVal)
                {
                    maxVal = current;
                    maxLinearIdx = linearIdx;
                }
            }
        }

        Console.WriteLine($"\nмінімальний елемент: {minVal} (лінійний індекс: {minLinearIdx})");
        Console.WriteLine($"максимальний елемент: {maxVal} (лінійний індекс: {maxLinearIdx})");

        long sum = 0;
        int start = Math.Min(minLinearIdx, maxLinearIdx) + 1;
        int end = Math.Max(minLinearIdx, maxLinearIdx);

        if (start < end)
        {
            for (int k = start; k < end; k++)
            {
                int row = k / N;
                int col = k % N;
                sum += arr[row, col];
            }
            Console.WriteLine($"\nсума елементів між мінімальним та максимальним: {sum}");
        }
        else
        {
            Console.WriteLine("\nміж мінімальним та максимальним елементами немає інших елементів для підсумовування.");
        }

        Console.WriteLine("\nнатисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }
}