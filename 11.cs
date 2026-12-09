using System;

class SquareDrawer
{
    static void Main()
    {
        Console.WriteLine("Ведіть довжину сторони квадрата:");
        if (!int.TryParse(Console.ReadLine(), out int side) || side <= 0)
        {
            Console.WriteLine("помилка: сторона має бути додатним цілим числом.");
            return;
        }

        Console.WriteLine("ведіть символ для малювання:");
        string input = Console.ReadLine();
        
        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("помилка: символ не може бути порожнім");
            return;
        }

        char symbol = input[0];

        Console.WriteLine("\nрезультат:");
        DrawSquare(side, symbol);
        
        Console.WriteLine("\nнатисніть будь-яку клавішу для виходу");
        Console.ReadKey();
    }

    /// <summary>
    /// </summary>
    /// <param name="side">Довжина сторони квадрата.</param>
    /// <param name="symbol">Символ для відображення.</param>
    public static void DrawSquare(int side, char symbol)
    {
        for (int i = 0; i < side; i++)
        {
            for (int j = 0; j < side; j++)
            {
                Console.Write(symbol);
            }
            Console.WriteLine();
        }
    }
}