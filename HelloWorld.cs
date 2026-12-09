using System;

class Journal
{
    private string name;
    private int foundingYear;
    private string description;
    private string contactPhone;
    private string contactEmail;


    public string GetName()
    {
        return name;
    }

    public void SetName(string newName)
    {
        name = newName;
    }

    public int GetFoundingYear()
    {
        return foundingYear;
    }

    public void SetFoundingYear(int year)
    {
        if (year > 0 && year <= DateTime.Now.Year)
        {
            foundingYear = year;
        }
        else
        {
            Console.WriteLine("помилка: рік заснування має бути коректним");
        }
    }

    public string GetDescription()
    {
        return description;
    }

    public void SetDescription(string newDescription)
    {
        description = newDescription;
    }

    public string GetContactPhone()
    {
        return contactPhone;
    }

    public void SetContactPhone(string phone)
    {
        contactPhone = phone;
    }

    public string GetContactEmail()
    {
        return contactEmail;
    }

    public void SetContactEmail(string email)
    {
        contactEmail = email;
    }

    public void InputData()
    {
        Console.WriteLine("ведіть дані про журнал:");

        Console.Write("назва журналу: ");
        SetName(Console.ReadLine());

        int year;
        while (true)
        {
            Console.Write("рік заснування: ");
            if (int.TryParse(Console.ReadLine(), out year))
            {
                if (year > 0 && year <= DateTime.Now.Year)
                {
                    SetFoundingYear(year);
                    break;
                }
                else
                {
                    Console.WriteLine("помилка: Ведіть коректний рік");
                }
            }
            else
            {
                Console.WriteLine("помилка: Ведіть ціле число");
            }
        }

        Console.Write("Опис журналу: ");
        SetDescription(Console.ReadLine());

        Console.Write("Контактний телефон: ");
        SetContactPhone(Console.ReadLine());

        Console.Write("Контактний email: ");
        SetContactEmail(Console.ReadLine());
    }

    public void DisplayInfo()
    {
        Console.WriteLine("\nІнформація про журнал");
        Console.WriteLine($"Назва:           {GetName()}");
        Console.WriteLine($"Рік заснування:  {GetFoundingYear()}");
        Console.WriteLine($"Опис:            {GetDescription()}");
        Console.WriteLine($"Телефон:         {GetContactPhone()}");
        Console.WriteLine($"Email:           {GetContactEmail()}");
        Console.WriteLine("--------------------------------");
    }
}

class Program
{
    static void Main()
    {
        Journal myJournal = new Journal();
        myJournal.InputData();
        myJournal.DisplayInfo();

        Console.WriteLine("\nдемонстрація роботи методів доступу:");
        Console.WriteLine($"поточна назва: {myJournal.GetName()}");
        
        Console.Write("Ведіть новий номер телефону для зміни: ");
        string newPhone = Console.ReadLine();
        myJournal.SetContactPhone(newPhone);
        
        Console.WriteLine($"оновлений телефон: {myJournal.GetContactPhone()}");

        Console.WriteLine("\nнатисніть будь-яку клавішу для виходу");
        Console.ReadKey();
    }
}