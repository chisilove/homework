using System;
using System.Collections.Generic;

class SimpleCalculator
{
    static void Main()
    {
        Console.WriteLine("Простий Калькулятор");
        Console.WriteLine("ведіть вираз:");
        Console.Write("> ");

        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("помилка: ведено порожній рядок.");
            return;
        }

        try
        {
            int result = CalculateExpression(input);
            Console.WriteLine($"\nрезультат: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nпомилка при обчисленні: {ex.Message}");
        }

        Console.WriteLine("\nнатисніть будь яку клавішу для виходу");
        Console.ReadKey();
    }

    static int CalculateExpression(string expression)
    {
        string cleanExpr = expression.Replace(" ", "");

        if (cleanExpr.Length == 0)
            throw new Exception("вираз не може бути порожнім після видалення пробілів");

        List<int> numbers = new List<int>();
        
        int currentNumber = 0;
        bool isNegative = false; 
        bool hasNumberStarted = false; 
        int i = 0;

        if (cleanExpr[0] == '-')
        {
            isNegative = true;
            i = 1;
        }
        else if (cleanExpr[0] == '+')
        {
            i = 1;
        }

        while (i < cleanExpr.Length)
        {
            char c = cleanExpr[i];

            if (char.IsDigit(c))
            {
                hasNumberStarted = true;
                currentNumber = currentNumber * 10 + (c - '0');
            }
            else if (c == '+' || c == '-')
            {
                if (!hasNumberStarted)
                {
                    if (c == '-')
                    {
                        isNegative = true;
                        i++;
                        continue;
                    }
                    else if (c == '+')
                    {
                        isNegative = false;
                        i++;
                        continue;
                    }
                    else
                    {
                         throw new Exception($"невірний синтаксис біля позиції {i}");
                    }
                }

                numbers.Add(isNegative ? -currentNumber : currentNumber);
                currentNumber = 0;
                hasNumberStarted = false;
                isNegative = (c == '-');
            }
            else
            {
                throw new Exception($"недопустимий символ '{c}' у виразі");
            }

            i++;
        }

        if (!hasNumberStarted && numbers.Count == 0)
             throw new Exception("у виразі немає чисел");
        
        numbers.Add(isNegative ? -currentNumber : currentNumber);

        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }

        return sum;
    }
}