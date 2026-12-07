using System;

namespace MatrixCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Калькулятор Матриць");

            while (true)
            {
                Console.WriteLine("\nоберіть операцію:");
                Console.WriteLine("1. множення матриці на число");
                Console.WriteLine("2. додавання матриць");
                Console.WriteLine("3. добуток матриць");
                Console.WriteLine("0. вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        MultiplyByScalar();
                        break;
                    case "2":
                        AddMatrices();
                        break;
                    case "3":
                        MultiplyMatrices();
                        break;
                    case "0":
                        Console.WriteLine("До побачення");
                        return;
                    default:
                        Console.WriteLine("невірний вибір спробуйте ще раз");
                        break;
                }
            }
        }

        static int[,] InputMatrix(string name)
        {
            int rows, cols;

            while (true)
            {
                Console.Write($"\nведіть кількість рядків для матриці {name}: ");
                if (!int.TryParse(Console.ReadLine(), out rows) || rows <= 0)
                {
                    Console.WriteLine("помилка: введіть додатне ціле число");
                    continue;
                }

                Console.Write($"ведіть кількість стовпців для матриці {name}: ");
                if (!int.TryParse(Console.ReadLine(), out cols) || cols <= 0)
                {
                    Console.WriteLine("помилка: введіть додатне ціле число");
                    continue;
                }
                break;
            }

            int[,] matrix = new int[rows, cols];
            Console.WriteLine($"ведіть елементи матриці {name} ({rows}x{cols}):");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    while (true)
                    {
                        Console.Write($"Елемент [{i + 1}, {j + 1}]: ");
                        if (int.TryParse(Console.ReadLine(), out matrix[i, j]))
                        {
                            break;
                        }
                        Console.WriteLine("помилка: введіть ціле число");
                    }
                }
            }

            return matrix;
        }

        static void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                Console.Write("| ");
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{matrix[i, j],4} ");
                }
                Console.WriteLine("|");
            }
        }

        static void MultiplyByScalar()
        {
            int[,] matrix = InputMatrix("A");
            
            int scalar;
            while (true)
            {
                Console.Write("\nведіть число-множник: ");
                if (int.TryParse(Console.ReadLine(), out scalar))
                    break;
                Console.WriteLine("помилка: введіть ціле число");
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = matrix[i, j] * scalar;
                }
            }

            Console.WriteLine("\nрезультат (Матриця A * Число):");
            PrintMatrix(result);
        }

        static void AddMatrices()
        {
            int[,] matrixA = InputMatrix("A");
            int[,] matrixB = InputMatrix("B");

            int rowsA = matrixA.GetLength(0);
            int colsA = matrixA.GetLength(1);
            int rowsB = matrixB.GetLength(0);
            int colsB = matrixB.GetLength(1);

            if (rowsA != rowsB || colsA != colsB)
            {
                Console.WriteLine("\nпомилка: для додавання розміри матриць повинні збігатися");
                return;
            }

            int[,] result = new int[rowsA, colsA];

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsA; j++)
                {
                    result[i, j] = matrixA[i, j] + matrixB[i, j];
                }
            }

            Console.WriteLine("\nрезультат (Матриця A + Матриця B):");
            PrintMatrix(result);
        }

        static void MultiplyMatrices()
        {
            int[,] matrixA = InputMatrix("A");
            int[,] matrixB = InputMatrix("B");

            int rowsA = matrixA.GetLength(0);
            int colsA = matrixA.GetLength(1);
            int rowsB = matrixB.GetLength(0);
            int colsB = matrixB.GetLength(1);

            if (colsA != rowsB)
            {
                Console.WriteLine($"\nпомилка: Неможливо перемножити матриці розміром {rowsA}x{colsA} та {rowsB}x{colsB}");
                Console.WriteLine("кількість стовпців першої матриці має дорівнювати кількості рядків другої");
                return;
            }

            int[,] result = new int[rowsA, colsB];

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < colsA; k++)
                    {
                        sum += matrixA[i, k] * matrixB[k, j];
                    }
                    result[i, j] = sum;
                }
            }

            Console.WriteLine("\nрезультат (Матриця A * Матриця B):");
            PrintMatrix(result);
        }
    }
}