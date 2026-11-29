using education_sharp.Lab6_2.Wizards;

namespace education_sharp.Lab6_2;

public sealed class ArenaGame
{
    private const int WizardTypesCount = 6;
    private const int MinDamage = 10;
    private const int MaxDamage = 60;
    private const int MinHealth = 20;
    private const int MaxHealth = 80;

    private readonly Random _random;

    public ArenaGame(Random? random = null)
    {
        _random = random ?? Random.Shared;
    }

    public void Start()
    {
        List<AbstractWizard> enemies = CreateRandomWizards(2);
        Console.WriteLine("Ваши противники:");
        PrintWizards(enemies);

        List<AbstractWizard> allies = new();
        while (allies.Count < 2)
        {
            Console.WriteLine("Выберите мага:");
            PrintWizardTypes();

            int wizardType = ReadWizardType();
            allies.Add(CreateWizard(wizardType));
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Тренировать мага");
            Console.WriteLine("2. Начать бой");

            int action = Helper.TryParseStringToInt(Console.ReadLine(), false);
            if (action == 2)
            {
                break;
            }

            if (action != 1)
            {
                Console.WriteLine("Введите 1 или 2.");
                continue;
            }

            Console.WriteLine("Выберите мага для тренировки:");
            PrintWizards(allies);
            int wizardNumber = Helper.TryParseStringToInt(Console.ReadLine(), false);
            if (wizardNumber < 1 || wizardNumber > allies.Count)
            {
                Console.WriteLine($"Введите число от 1 до {allies.Count}.");
                continue;
            }

            allies[wizardNumber - 1].Train();
            Console.WriteLine("Маг потренирован:");
            PrintWizards(allies);
        }

        Console.WriteLine();
        Console.WriteLine("Ваши бойцы:");
        PrintWizards(allies);
        Console.WriteLine("НАЧНЕТСЯ БОЙ!");
        Console.WriteLine();

        new Arena(allies, enemies).Fight();

        Console.WriteLine();
        Console.WriteLine(allies.Count > 0
            ? "И ВЫ ПОБЕДИЛИ!!!!!!!!!!!!!!!!!!!!!!!!!!!!"
            : "ВЫ ПРОИГРАЛИ!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
    }

    private List<AbstractWizard> CreateRandomWizards(int count)
    {
        var wizards = new List<AbstractWizard>(count);
        for (int i = 0; i < count; i++)
        {
            wizards.Add(CreateWizard(_random.Next(WizardTypesCount)));
        }

        return wizards;
    }

    private AbstractWizard CreateWizard(int wizardType)
    {
        double damage = _random.Next(MinDamage, MaxDamage + 1);
        double health = _random.Next(MinHealth, MaxHealth + 1);

        return wizardType switch
        {
            0 => new Wizard(damage, health),
            1 => new FireWizard(damage, health),
            2 => new EarthWizard(damage, health),
            3 => new MetalWizard(damage, health),
            4 => new WaterWizard(damage, health),
            5 => new WoodWizard(damage, health),
            _ => throw new InvalidDataException("Неизвестный тип мага.")
        };
    }

    private static void PrintWizardTypes()
    {
        Console.WriteLine("1. Обычный маг");
        Console.WriteLine("2. Огненный маг");
        Console.WriteLine("3. Земляной маг");
        Console.WriteLine("4. Металлический маг");
        Console.WriteLine("5. Водяной маг");
        Console.WriteLine("6. Деревянный маг");
    }

    private static int ReadWizardType()
    {
        while (true)
        {
            int wizardType = Helper.TryParseStringToInt(Console.ReadLine(), false);
            if (wizardType >= 1 && wizardType <= WizardTypesCount)
            {
                return wizardType - 1;
            }

            Console.WriteLine("Введите число от 1 до 6.");
        }
    }

    private static void PrintWizards(List<AbstractWizard> wizards)
    {
        foreach (AbstractWizard wizard in wizards)
        {
            Console.WriteLine(
                $"{GetElementName(wizard.GetElement())} маг: " +
                $"Урон {wizard.CurrentDamage:0.##}; " +
                $"Здоровье {wizard.CurrentHealth:0.##}");
        }
    }

    private static string GetElementName(Element element)
    {
        return element switch
        {
            Element.Nothing => "обычный",
            Element.Fire => "огненный",
            Element.Earth => "земляной",
            Element.Metal => "металлический",
            Element.Water => "водяной",
            Element.Wood => "деревянный",
            _ => throw new InvalidDataException("Элемента не существует.")
        };
    }
}