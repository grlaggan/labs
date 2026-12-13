using education_sharp.Lab7_2;
using education_sharp.Lab8;
using education_sharp.Lab8.Disciplines;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace education_sharp;

public static class Program
{

    public static void Main(string[] args)
    {
        // Lab.Task1();
        // Console.WriteLine();
        //
        // Console.WriteLine($"Задание 2: {Lab.Task2()}");
        // Console.WriteLine();
        //
        // Lab.Task3();
        // Console.WriteLine();
        //
        // Console.WriteLine($"Задание 4: {Lab.Task4()}");
        // Console.WriteLine();
        //
        // Console.WriteLine($"Задание 5: {Lab.Task5()}");
        // Console.WriteLine();
        //
        // Console.WriteLine($"Задание 6: {Lab.Task6()}");

        try
        {
            ExecuteLab9();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
            return;
        }
    }

    private static void ExecuteLab2()
    {
        Lab2.Task1();
        Lab2.Task2();
        Lab2.Task3();
        Lab2.Task4();
        Lab2.Task5();
    }

    private static void ExecuteLab3()
    {
        Lab3.Task1();
        Lab3.Task2();
        Lab3.Task3();
        Lab3.Task4();
        Lab3.Task5();
        Lab3.Task6();
    }

    private static void ExecuteLab3_2()
    {
        Lab3_2.Task1();
        Lab3_2.Task2();
        Lab3_2.Task3();
        Lab3_2.Task4();
        Lab3_2.Task5();
        Lab3_2.Task6();
        Lab3_2.Task7();
        Lab3_2.Task8();
        Lab3_2.Task9();
    }

    private static void ExecuteLab4()
    {
        Lab4.Task1();
        Lab4.Task2();
        Lab4.Task3();
        Console.WriteLine(Lab4.Task4());
    }

    private static void ExecuteLab4_2()
    {
        // Lab4_2.Task1();
        // Lab4_2.Task2();
        // Lab4_2.Task3();
        // Lab4_2.Task4();
        // Lab4_2.Task5();
        // Lab4_2.Task6();
        // Lab4_2.Task7();
        // Lab4_2.Task8();
        Lab4_2.Task9();
    }

    private static void ExecuteLab5()
    {
        string name = Console.ReadLine() ?? throw new Exception("Имя не может быть пустым");
        int age = Helper.TryParseStringToInt(Console.ReadLine(), false);
        var cat = new Cat(name, age);

        while (cat.Health > 0)
        {
            Console.WriteLine("Выберите действие: 1 - покормить, 2 - наказать, 3 - поиграть, 4 - выйти");
            string input = Console.ReadLine() ?? throw new Exception("Ввод не может быть пустым");
            int action = Helper.TryParseStringToInt(input, false);

            switch (action)
            {
                case 1:
                    Console.WriteLine("Введите количество еды:");
                    int foodAmount = Helper.TryParseStringToInt(Console.ReadLine(), false);
                    cat.Feed(foodAmount);
                    Console.WriteLine($"Имя: {cat.Name}, Возраст: {cat.Age}, Здоровье: {cat.Health}, Настроение: {cat.Mood}, Цвет: {cat.Color}");
                    break;
                case 2:
                    Console.WriteLine("Введите количество урона:");
                    int punishmentAmount = Helper.TryParseStringToInt(Console.ReadLine(), false);
                    cat.Punish(punishmentAmount);
                    Console.WriteLine($"Имя: {cat.Name}, Возраст: {cat.Age}, Здоровье: {cat.Health}, Настроение: {cat.Mood}, Цвет: {cat.Color}");
                    break;
                case 3:
                    Console.WriteLine("Введите количество настроения:");
                    int moodCount = Helper.TryParseStringToInt(Console.ReadLine(), false);
                    cat.Play(moodCount);
                    Console.WriteLine($"Имя: {cat.Name}, Возраст: {cat.Age}, Здоровье: {cat.Health}, Настроение: {cat.Mood}, Цвет: {cat.Color}");
                    break;
                case 4:
                    return;
                default:
                    Console.WriteLine("Неверный выбор действия.");
                    break;
            }
        }

        Console.WriteLine($"Цвет кота: {cat.Color}");
    }

    private static void ExecuteLab5_2()
    {
        Lab5_2.Start();
    }

    private static void ExecuteLab5_3()
    {
        var car = new Car();

        car.Navigator();
        car.ChangeDirection(Direction.Left);
        car.Navigator();

        car.ChangeColor(Color.Blue);
        Console.WriteLine($"Цвет автомобиля: {car.GetColor()}");

        car.UpgradeCar(100);
        Console.WriteLine($"Расстояние за 2 часа: {car.ReturnDistance(2)} км");

        const string vin = "1HGBH41JXMN109186";
        const string vin2 = "1HGBH41JXMN109186_";
        if (Car.IsValidVin(vin) || !Car.IsValidVin(vin2))
        {
            Console.WriteLine("Валидация VIN работает корректно");
        }

        Console.WriteLine($"Расход топлива: {Car.CalculateFuelConsumption(500, 40)} л/100 км");
        Console.WriteLine($"Класс двигателя 1.2 л: {Car.GetEngineClass(1.2)}");
        Console.WriteLine($"Класс двигателя 1.6 л: {Car.GetEngineClass(1.6)}");
        Console.WriteLine($"Класс двигателя 2.5 л: {Car.GetEngineClass(2.5)}");
    }

    private static void ExecuteLab6_1()
    {
        var postOffice = new PostOffice(new List<Employee>
        {
            new Cashier("Анна", DateTime.UtcNow.AddDays(-120), 45000),
            new Operator("Иван", DateTime.UtcNow.AddMonths(-18), 55000) ,
            new Postman("Петр", DateTime.UtcNow.AddYears(-5), 40000)
        });

        postOffice.Pool();
        postOffice.Stat();
    }

    private static void ExecuteLab6_2()
    {
        new ArenaGame().Start();
    }

    private static void ExecuteLab7_2()
    {
        var cli = new SamokatCli();
        cli.Start();
    }

    private static void ExecuteLab8()
    {
        Discipline[] disciplines =
        [
            ProgrammingDiscipline.Create("Программирование", 75),
            HistoryDiscipline.Create("История", practiceCount: 3, passingScore: 70),
            MathematicalAnalysisDiscipline.Create("Математический анализ")
        ];

        var anna = Student.Create("Анна", "Иванова");
        anna.SetPracticeCount(disciplines[0], 5);
        anna.SetPracticeCount(disciplines[1], 3);
        anna.SetFinalTestScore(disciplines[1], 84);
        anna.SetFinalTestScore(disciplines[2], 81);

        var ivan = Student.Create("Иван", "Петров");
        ivan.SetPracticeCount(disciplines[0], 4);
        ivan.SetPracticeCount(disciplines[1], 2);
        ivan.SetFinalTestScore(disciplines[1], 65);
        ivan.SetFinalTestScore(disciplines[2], 68);

        List<Student> students = [anna, ivan];

        foreach (var student in students)
        {
            Console.WriteLine($"Отчёт для студента: {student.FullName}");
            foreach (var discipline in disciplines)
            {
                Console.WriteLine($"{discipline.Name}: {discipline.Check(student)}");
            }

            Console.WriteLine();
        }
    }

    private static void ExecuteLab9()
    {
        education_sharp.Lab9.Lab9Runner.Run();
    }
}
