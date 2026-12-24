using System;
using System.Collections.Generic;

namespace MorseTranslator
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<char, string> morseCode = new Dictionary<char, string>()
            {
                {'А', ".-"},    {'Б', "-..."},  {'В', ".--"},   {'Г', "--."},
                {'Ґ', "--."},   {'Д', "-.."},   {'Е', "."},     {'Є', "..-"},
                {'Ж', "...-"},  {'З', "--.."},  {'И', ".."},    {'І', ".."},
                {'Ї', ".---"},  {'Й', ".---"},  {'К', "-.-"},   {'Л', ".-.."},
                {'М', "--"},    {'Н', "-."},    {'О', "---"},   {'П', ".--."},
                {'Р', ".-."},   {'С', "..."},   {'Т', "-"},     {'У', "..-"},
                {'Ф', "..-."},  {'Х', "...."},  {'Ц', "-.-."},  {'Ч', "---."},
                {'Ш', "----"},  {'Щ', "--.-"},  {'Ь', "-..-"},  {'Ю', "..--"},
                {'Я', ".-.-"},
                {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"},
                {'4', "....-"}, {'5', "....."}, {'6', "-...."}, {'7', "--..."},
                {'8', "---.."}, {'9', "----."},
                {' ', "/"},     {'.', ".-.-.-"}, {',', "--..--"},
                {'?', "..--.."}, {'!', "-.-.--"}, {'-', "-....-"}
            };

            Console.WriteLine("переклад морзе");
            Console.WriteLine("1 Текст в Морзе");
            Console.WriteLine("2 Морзе в текст");
            Console.Write("обери цифру: ");
            
            string vibor = Console.ReadLine();

            if (vibor == "1")
            {
                Console.WriteLine("\nвведи текст українською:");
                string input = Console.ReadLine();
                input = input.ToUpper();
                string result = "";

                foreach (char c in input)
                {
                    if (morseCode.ContainsKey(c))
                    {
                        result += morseCode[c] + " "; 
                    }
                    else
                    {
                        result += "? "; 
                    }
                }

                Console.WriteLine("\nрезультат в морзе:");
                Console.WriteLine(result);
            }
            else if (vibor == "2")
            {
                Console.WriteLine("\nвведи код морзе (розділяй літери пробілом а слов /):");
                Console.WriteLine("наприклад: ... --- ...");
                string morseInput = Console.ReadLine();

                string[] parts = morseInput.Split(' ');
                string decodedText = "";

                foreach (string part in parts)
                {
                    bool found = false;

                    foreach (var pair in morseCode)
                    {
                        if (pair.Value == part)
                        {
                            decodedText += pair.Key;
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        if (part == "/")
                        {
                            decodedText += " ";
                        }
                        else if (part != "")
                        {
                            decodedText += "?";
                        }
                    }
                }

                Console.WriteLine("\nрозшифрований текст:");
                Console.WriteLine(decodedText);
            }
            else
            {
                Console.WriteLine("ти ввів шось не те. перезапусти програму");
            }

            Console.WriteLine("\nнатисни клавішу для виходу");
            Console.ReadKey();
        }
    }
}