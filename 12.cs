using System;

class PalindromeChecker
{
    static void Main()
    {
        Console.WriteLine("ведіть ціле число:");
        
        if (long.TryParse(Console.ReadLine(), out long number))
        {
            bool isPalindrome = IsNumberPalindrome(number);
            
            if (isPalindrome)
                Console.WriteLine($"{number} — це паліндром");
            else
                Console.WriteLine($"{number} — це не паліндром");
        }
        else
        {
            Console.WriteLine("ведіть коректне ціле число");
        }

        Console.WriteLine("\nнатисніть будь-яку клавішу для виходу");
        Console.ReadKey();
    }

    public static bool IsNumberPalindrome(long number)
    {
        if (number < 0)
            return false;

        long originalNumber = number;
        long reversedNumber = 0;

        while (number > 0)
        {
            int digit = (int)(number % 10);
            reversedNumber = reversedNumber * 10 + digit;
            number /= 10;
        }

        return originalNumber == reversedNumber;
    }
}