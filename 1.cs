using System;

class Program
{
    static void Main()
    {
        double[] A = new double[5];
        double[,] B = new double[3, 4];

        Random rand = new Random();

        Console.WriteLine("ведіть 5 чисел для масиву A:");
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write($"A[{i}] = ");
            A[i] = double.Parse(Console.ReadLine());
        }

        for (int i = 0; i < B.GetLength(0); i++)
        {
            for (int j = 0; j < B.GetLength(1); j++)
            {
                B[i, j] = Math.Round(rand.NextDouble() * 20 - 10, 2);
            }
        }

        Console.WriteLine("\nмасив A:");
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write($"{A[i],8:F2} ");
        }
        Console.WriteLine();

        Console.WriteLine("\nмасив B:");
        for (int i = 0; i < B.GetLength(0); i++)
        {
            for (int j = 0; j < B.GetLength(1); j++)
            {
                Console.Write($"{B[i, j],8:F2} ");
            }
            Console.WriteLine();
        }

        double max = A[0];
        double min = A[0];
        double sum = 0;
        double product = 1;
        double sumEvenA = 0;
        double sumOddColumnsB = 0;

        for (int i = 0; i < A.Length; i++)
        {
            if (A[i] > max) max = A[i];
            if (A[i] < min) min = A[i];

            sum += A[i];
            product *= A[i];

            if (A[i] % 2 == 0)
            {
                sumEvenA += A[i];
            }
        }

        for (int i = 0; i < B.GetLength(0); i++)
        {
            for (int j = 0; j < B.GetLength(1); j++)
        {
            if (B[i, j] > max) max = B[i, j];
            if (B[i, j] < min) min = B[i, j];

            sum += B[i, j];
            product *= B[i, j];

            if (j % 2 != 0)
            {
                sumOddColumnsB += B[i, j];
            }
        }
        }

        Console.WriteLine($"\nзагальний максимальний елемент: {max:F2}");
        Console.WriteLine($"загальний мінімальний елемент: {min:F2}");
        Console.WriteLine($"загальна сума всіх елементів: {sum:F2}");
        Console.WriteLine($"загальний добуток усіх елементів: {product:F2}");
        Console.WriteLine($"сума парних елементів масиву A: {sumEvenA:F2}");
        Console.WriteLine($"сума непарних стовпців масиву B: {sumOddColumnsB:F2}");
    }
}