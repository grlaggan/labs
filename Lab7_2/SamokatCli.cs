namespace education_sharp.Lab7_2;

public class SamokatCli
{
    private readonly Factory _factory;

    public SamokatCli()
    {
        _factory = CreateDemoFactory();
    }

    public void Start()
    {
        try
        {
            while (true)
            {
                PrintMenu();
                switch (ReadInt("Команда: "))
                {
                    case 1:
                        PrintInventory();
                        break;
                    case 2:
                        TuneAutomatically();
                        break;
                    case 3:
                        TuneManually();
                        break;
                    case 4:
                        RunTechnicalControl();
                        break;
                    case 5:
                        SellSamokat();
                        break;
                    case 6:
                        Console.WriteLine(_factory.GetBalanceReport());
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nВвод завершен.");
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== Магазин самокатов ===");
        Console.WriteLine("1. Показать склад");
        Console.WriteLine("2. Автоматический тюнинг одного самоката");
        Console.WriteLine("3. Ручной тюнинг одного самоката");
        Console.WriteLine("4. Технический контроль");
        Console.WriteLine("5. Продать самокат");
        Console.WriteLine("6. Отчет о доходах и расходах");
        Console.WriteLine("0. Выход");
    }

    private void PrintInventory()
    {
        Console.WriteLine($"Самокаты без тюнинга: {_factory.SamokatsFromChina.Count}");
        foreach (var samokat in _factory.SamokatsFromChina)
        {
            samokat.PrintInfo();
            Console.WriteLine();
        }

        Console.WriteLine($"Самокаты с тюнингом: {_factory.SamokatWithTuning.Count}");
        foreach (var samokat in _factory.SamokatWithTuning)
        {
            samokat.PrintInfo();
            Console.WriteLine();
        }

        Console.WriteLine($"Двигатели: {_factory.Engines.Count}; " +
                          $"аккумуляторы: {_factory.Batteries.Count}; " +
                          $"колеса: {_factory.Wheels.Count}");
    }

    private void TuneAutomatically()
    {
        var samokat = SelectSamokatForTuning();
        if (samokat == null)
            return;

        var type = ReadCustomerType();
        try
        {
            var tunedSamokat = _factory.MakeTuningAutomatically(samokat, type);
            Console.WriteLine($"Самокат {tunedSamokat.Id} автоматически настроен:");
            tunedSamokat.PrintInfo();
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Автоматический тюнинг не выполнен: {exception.Message}");
        }
    }

    private void TuneManually()
    {
        var samokat = SelectSamokatForTuning();
        if (samokat == null)
            return;

        var headlights = ReadYesNo("Установить фары? (д/н): ");
        var trunk = ReadYesNo("Установить багажник? (д/н): ");
        var stickers = ReadYesNo("Добавить наклейки? (д/н): ");

        try
        {
            var tunedSamokat = _factory.MakeTuning(samokat, headlights, trunk, stickers);
            Console.WriteLine($"Ручной тюнинг самоката {tunedSamokat.Id} завершен:");
            tunedSamokat.PrintInfo();
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Тюнинг не выполнен: {exception.Message}");
        }
    }

    private Samokat? SelectSamokatForTuning()
    {
        if (_factory.SamokatsFromChina.Count == 0)
        {
            Console.WriteLine("Нет самокатов без тюнинга.");
            return null;
        }

        Console.WriteLine("Выберите самокат для тюнинга (0 — отмена):");
        for (var index = 0; index < _factory.SamokatsFromChina.Count; index++)
        {
            var samokat = _factory.SamokatsFromChina[index];
            Console.WriteLine($"{index + 1}. {samokat.Id} — {samokat.MotorPower} Вт, " +
                              $"{samokat.Mass:F1} кг, {samokat.Speed:F1} км/ч, " +
                              $"колеса: {samokat.Wheel.Type}");
        }

        while (true)
        {
            var choice = ReadInt("Номер самоката: ");
            if (choice == 0)
                return null;
            if (choice > 0 && choice <= _factory.SamokatsFromChina.Count)
                return _factory.SamokatsFromChina[choice - 1];
            Console.WriteLine("Выберите номер из списка или 0 для отмены.");
        }
    }

    private void RunTechnicalControl()
    {
        var rejected = _factory.TechnicalControl();
        Console.WriteLine($"Техконтроль завершен. Списано самокатов: {rejected}.");
    }

    private void SellSamokat()
    {
        Console.Write("ФИО покупателя: ");
        var name = ReadRequiredLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("ФИО не может быть пустым.");
            return;
        }

        var hasLicense = ReadYesNo("Есть водительское удостоверение? (д/н): ");
        var type = ReadCustomerType();
        var customer = Customer.Create(name, hasLicense, type);

        try
        {
            var samokat = _factory.Sell(customer);
            Console.WriteLine($"Самокат продан покупателю {customer.FIO}:");
            samokat.PrintInfo();
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Продажа не выполнена: {exception.Message}");
        }
    }

    private static CustomerType ReadCustomerType()
    {
        Console.WriteLine("Тип покупателя:");
        Console.WriteLine("1. Студент (самый дешевый)");
        Console.WriteLine("2. Слабый ездок (масса до 30 кг)");
        Console.WriteLine("3. Богатый покупатель (легкосплавные колеса)");
        Console.WriteLine("4. Курьер (внедорожные колеса и багажник)");
        Console.WriteLine("5. Поклонник аниме (наклейки)");
        Console.WriteLine("6. Гонщик (максимальная скорость)");

        while (true)
        {
            switch (ReadInt("Выберите тип: "))
            {
                case 1: return CustomerType.PoorStudent;
                case 2: return CustomerType.WeakRider;
                case 3: return CustomerType.Rich;
                case 4: return CustomerType.Courier;
                case 5: return CustomerType.AnimeFan;
                case 6: return CustomerType.Racer;
                default:
                    Console.WriteLine("Выберите число от 1 до 6.");
                    break;
            }
        }
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = ReadRequiredLine().Trim().ToLowerInvariant();
            if (input is "д" or "да" or "y" or "yes")
                return true;
            if (input is "н" or "нет" or "n" or "no")
                return false;
            Console.WriteLine("Введите «д» или «н».");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(ReadRequiredLine(), out var value))
                return value;
            Console.WriteLine("Введите целое число.");
        }
    }

    private static string ReadRequiredLine()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }

    private static Factory CreateDemoFactory()
    {
        var factory = new Factory();

        factory.AddSamokat(Samokat.Create(
            Engine.Create(250, 5000, 4),
            Battery.Create(1000, 2500, 5),
            Wheel.Create(1000, 2),
            Base.Create(3000, 5, BaseType.Light)));

        factory.AddSamokat(Samokat.Create(
            Engine.Create(500, 8000, 6),
            Battery.Create(2000, 4500, 7),
            Wheel.Create(1000, 2),
            Base.Create(4500, 8, BaseType.Mid)));

        factory.AddSamokat(Samokat.Create(
            Engine.Create(750, 12000, 8),
            Battery.Create(2000, 4500, 7),
            Wheel.Create(2500, 2.5, WheelType.LightAlloy),
            Base.Create(6000, 12, BaseType.Heavy)));

        factory.AddSamokat(Samokat.Create(
            Engine.Create(250, 5000, 4),
            Battery.Create(1000, 2500, 5),
            Wheel.Create(1000, 2),
            Base.Create(8000, 300, BaseType.Heavy)));

        factory.AddEngine(Engine.Create(500, 8000, 6));
        factory.AddEngine(Engine.Create(750, 12000, 8));
        factory.AddBattery(Battery.Create(2000, 4500, 7));
        factory.AddWheel(Wheel.Create(2500, 2.5, WheelType.LightAlloy));
        factory.AddWheel(Wheel.Create(2000, 3, WheelType.AllTerrain));

        return factory;
    }
}
