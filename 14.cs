using System;

class Website
{
    private string name;
    private string url;
    private string description;
    private string ipAddress;


    public string GetName()
    {
        return name;
    }

    public void SetName(string newName)
    {
        name = newName;
    }

    public string GetUrl()
    {
        return url;
    }

    public void SetUrl(string newUrl)
    {
        url = newUrl;
    }

    public string GetDescription()
    {
        return description;
    }

    public void SetDescription(string newDescription)
    {
        description = newDescription;
    }

    public string GetIpAddress()
    {
        return ipAddress;
    }

    public void SetIpAddress(string newIpAddress)
    {
        ipAddress = newIpAddress;
    }

    public void InputData()
    {
        Console.WriteLine("ведіть дані про веб-сайт:");

        Console.Write("назва сайту: ");
        SetName(Console.ReadLine());

        Console.Write("шлях до сайту (URL): ");
        SetUrl(Console.ReadLine());

        Console.Write("опис сайту: ");
        SetDescription(Console.ReadLine());

        Console.Write("IP-адреса сайту: ");
        SetIpAddress(Console.ReadLine());
    }

    public void DisplayInfo()
    {
        Console.WriteLine("\nІнформація про веб-сайт");
        Console.WriteLine($"Назва:       {GetName()}");
        Console.WriteLine($"URL:         {GetUrl()}");
        Console.WriteLine($"Опис:        {GetDescription()}");
        Console.WriteLine($"IP-адреса:   {GetIpAddress()}");
        Console.WriteLine("--------------------------------");
    }
}

class Program
{
    static void Main()
    {
        Website mySite = new Website();

        mySite.InputData();

        mySite.DisplayInfo();

        Console.WriteLine("\nзміна назви сайту через метод SetName");
        mySite.SetName("новий Назва Сайту");
        Console.WriteLine($"нова назва: {mySite.GetName()}");

        Console.WriteLine("\nнатисніть будь-яку клавішу для виходу");
        Console.ReadKey();
    }
}