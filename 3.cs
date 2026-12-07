using System;

class CaesarCipher
{
    static void Main()
    {
        Console.WriteLine("Шифр Цезаря");

        Console.Write("ведіть рядок для шифрування: ");
        string inputText = Console.ReadLine();

        int shift = 0;
        bool validShift = false;

        while (!validShift)
        {
            Console.Write("ведіть ключ зсуву (наприклад 3): ");
            string shiftInput = Console.ReadLine();
            
            if (int.TryParse(shiftInput, out shift))
            {
                validShift = true;
            }
            else
            {
                Console.WriteLine("помилка: будь ласка введіть ціле число");
            }
        }

        shift = ((shift % 26) + 26) % 26;

        string encryptedText = Encrypt(inputText, shift);
        Console.WriteLine($"\nзашифрований текст: {encryptedText}");

        string decryptedText = Decrypt(encryptedText, shift);
        Console.WriteLine($"розшифрований текст: {decryptedText}");

        if (inputText == decryptedText)
        {
            Console.WriteLine("\nуспіх: Оригінал та розшифрований текст збігаються");
        }
        else
        {
            Console.WriteLine("\nпомилка: Тексти не збігаються");
        }

        Console.WriteLine("\nнатисніть будь-яку клавішу для виходу");
        Console.ReadKey();
    }

    public static string Encrypt(string text, int shift)
    {
        return Transform(text, shift);
    }

    public static string Decrypt(string text, int shift)
    {
        return Transform(text, -shift);
    }

    private static string Transform(string text, int shift)
    {
        char[] result = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c >= 'a' && c <= 'z')
            {
                int offset = c - 'a';
                int shifted = (offset + shift) % 26;
                if (shifted < 0) shifted += 26;
                result[i] = (char)('a' + shifted);
            }
            else if (c >= 'A' && c <= 'Z')
            {
                int offset = c - 'A';
                int shifted = (offset + shift) % 26;
                if (shifted < 0) shifted += 26;
                result[i] = (char)('A' + shifted);
            }
            else
            {
                result[i] = c;
            }
        }

        return new string(result);
    }
}