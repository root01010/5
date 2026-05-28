using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

class Program
{
    static readonly string DataDir = "data";
    static readonly string UsersFile = Path.Combine(DataDir, "users.csv");
    static readonly string CarsFile = Path.Combine(DataDir, "cars.csv");

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Directory.CreateDirectory(DataDir);
        EnsureFiles();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("===== АВТОСАЛОН: ЛАБОРАТОРНА РОБОТА №5 =====");
        Console.ResetColor();

        bool loggedIn = false;
        string currentUser = "";

        while (!loggedIn)
        {
            Console.WriteLine("\n1. Реєстрація");
            Console.WriteLine("2. Авторизація");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть пункт: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": RegisterUser(); break;
                case "2": loggedIn = LoginUser(out currentUser); break;
                case "0": return;
                default: ShowError("Невірний пункт меню."); break;
            }
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nВітаємо, {currentUser}! Ви увійшли до системи.");
        Console.ResetColor();

        bool exit = false;
        while (!exit)
        {
            ShowMainMenu();
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": ShowCars(); break;
                case "2": AddCar(); break;
                case "3": SearchCar(); break;
                case "4": DeleteCar(); break;
                case "5": ShowStatistics(); break;
                case "6": ExportReport(); break;
                case "0": exit = true; break;
                default: ShowError("Невірний пункт меню."); break;
            }
        }

        Console.WriteLine("Роботу програми завершено.");
    }

    static void ShowMainMenu()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n========== МЕНЮ АВТОСАЛОНУ ==========");
        Console.ResetColor();
        Console.WriteLine("1. Переглянути автомобілі з CSV");
        Console.WriteLine("2. Додати автомобіль");
        Console.WriteLine("3. Пошук автомобіля за маркою");
        Console.WriteLine("4. Видалити автомобіль за номером");
        Console.WriteLine("5. Статистика автосалону");
        Console.WriteLine("6. Експорт звіту у файл report.txt");
        Console.WriteLine("0. Вихід");
        Console.Write("Оберіть пункт: ");
    }

    static void EnsureFiles()
    {
        if (!File.Exists(UsersFile))
            File.WriteAllText(UsersFile, "login,password\n", Encoding.UTF8);

        if (!File.Exists(CarsFile))
        {
            File.WriteAllText(CarsFile,
                "brand,model,year,price\n" +
                "Toyota,Camry,2020,21500\n" +
                "BMW,X5,2019,42000\n" +
                "Tesla,Model 3,2021,35000\n" +
                "Audi,A6,2018,28000\n" +
                "Hyundai,Tucson,2022,26500\n", Encoding.UTF8);
        }
    }

    static void RegisterUser()
    {
        Console.Write("Введіть логін: ");
        string login = (Console.ReadLine() ?? "").Trim();
        Console.Write("Введіть пароль: ");
        string password = (Console.ReadLine() ?? "").Trim();

        if (login == "" || password == "")
        {
            ShowError("Логін і пароль не можуть бути порожніми.");
            return;
        }

        List<string[]> users = ReadCsv(UsersFile);
        if (users.Skip(1).Any(u => u.Length >= 1 && u[0].Equals(login, StringComparison.OrdinalIgnoreCase)))
        {
            ShowError("Користувач з таким логіном уже існує.");
            return;
        }

        File.AppendAllText(UsersFile, $"{EscapeCsv(login)},{EscapeCsv(password)}\n", Encoding.UTF8);
        ShowSuccess("Реєстрація виконана успішно.");
    }

    static bool LoginUser(out string login)
    {
        login = "";
        Console.Write("Логін: ");
        string inputLogin = (Console.ReadLine() ?? "").Trim();
        Console.Write("Пароль: ");
        string inputPassword = (Console.ReadLine() ?? "").Trim();

        List<string[]> users = ReadCsv(UsersFile);
        foreach (var user in users.Skip(1))
        {
            if (user.Length >= 2 && user[0] == inputLogin && user[1] == inputPassword)
            {
                login = inputLogin;
                return true;
            }
        }

        ShowError("Невірний логін або пароль.");
        return false;
    }

    static void ShowCars()
    {
        List<string[]> cars = ReadCsv(CarsFile);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n№ | Марка | Модель | Рік | Ціна");
        Console.ResetColor();

        int number = 1;
        foreach (var car in cars.Skip(1))
        {
            if (car.Length < 4)
            {
                ShowError("Пропущено некоректний рядок CSV.");
                continue;
            }
            Console.WriteLine($"{number}. {car[0]} | {car[1]} | {car[2]} | {car[3]} $");
            number++;
        }
    }

    static void AddCar()
    {
        Console.Write("Марка: ");
        string brand = Console.ReadLine() ?? "";
        Console.Write("Модель: ");
        string model = Console.ReadLine() ?? "";
        int year = ReadInt("Рік випуску: ", 1900, 2100);
        double price = ReadDouble("Ціна ($): ", 0, 10000000);

        File.AppendAllText(CarsFile, $"{EscapeCsv(brand)},{EscapeCsv(model)},{year},{price.ToString(CultureInfo.InvariantCulture)}\n", Encoding.UTF8);
        ShowSuccess("Автомобіль додано до CSV-файлу.");
    }

    static void SearchCar()
    {
        Console.Write("Введіть марку для пошуку: ");
        string brand = (Console.ReadLine() ?? "").Trim();
        List<string[]> cars = ReadCsv(CarsFile);
        bool found = false;

        foreach (var car in cars.Skip(1))
        {
            if (car.Length >= 4 && car[0].Contains(brand, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Знайдено: {car[0]} {car[1]}, {car[2]} р., {car[3]} $");
                found = true;
            }
        }

        if (!found) ShowError("Автомобіль не знайдено.");
    }

    static void DeleteCar()
    {
        List<string[]> cars = ReadCsv(CarsFile);
        ShowCars();
        int index = ReadInt("Введіть номер автомобіля для видалення: ", 1, cars.Count - 1);

        var lines = File.ReadAllLines(CarsFile, Encoding.UTF8).ToList();
        lines.RemoveAt(index);
        File.WriteAllLines(CarsFile, lines, Encoding.UTF8);
        ShowSuccess("Автомобіль видалено з CSV-файлу.");
    }

    static void ShowStatistics()
    {
        List<string[]> cars = ReadCsv(CarsFile);
        var prices = new List<double>();
        foreach (var car in cars.Skip(1))
        {
            if (car.Length >= 4 && double.TryParse(car[3], NumberStyles.Any, CultureInfo.InvariantCulture, out double price))
                prices.Add(price);
        }

        if (prices.Count == 0)
        {
            ShowError("Немає даних для статистики.");
            return;
        }

        Console.WriteLine($"Кількість автомобілів: {prices.Count}");
        Console.WriteLine($"Найдешевший автомобіль: {prices.Min()} $");
        Console.WriteLine($"Найдорожчий автомобіль: {prices.Max()} $");
        Console.WriteLine($"Середня ціна: {Math.Round(prices.Average(), 2)} $");
    }

    static void ExportReport()
    {
        List<string[]> cars = ReadCsv(CarsFile);
        string reportPath = Path.Combine(DataDir, "report.txt");
        using StreamWriter writer = new StreamWriter(reportPath, false, Encoding.UTF8);
        writer.WriteLine("Звіт автосалону");
        writer.WriteLine("Дата: " + DateTime.Now);
        writer.WriteLine("Кількість автомобілів: " + (cars.Count - 1));
        writer.WriteLine();
        foreach (var car in cars.Skip(1))
        {
            if (car.Length >= 4)
                writer.WriteLine($"{car[0]} {car[1]} | {car[2]} | {car[3]} $");
        }
        ShowSuccess($"Звіт створено: {reportPath}");
    }

    static List<string[]> ReadCsv(string path)
    {
        var result = new List<string[]>();
        foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            result.Add(line.Split(','));
        }
        return result;
    }

    static int ReadInt(string message, int min, int max)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            ShowError($"Введіть ціле число від {min} до {max}.");
        }
    }

    static double ReadDouble(string message, double min, double max)
    {
        while (true)
        {
            Console.Write(message);
            string text = (Console.ReadLine() ?? "").Replace(',', '.');
            if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= min && value <= max)
                return value;
            ShowError($"Введіть число від {min} до {max}.");
        }
    }

    static string EscapeCsv(string value) => value.Replace(",", " ").Trim();

    static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    static void ShowSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
