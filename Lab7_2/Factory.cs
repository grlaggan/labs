namespace education_sharp.Lab7_2;

public class Factory
{
    public List<Samokat> SamokatsFromChina { get; } = [];
    public List<SuperSamokat> SamokatWithTuning { get; } = [];
    public List<Engine> Engines { get; } = [];
    public List<Battery> Batteries { get; } = [];
    public List<Wheel> Wheels { get; } = [];

    public double Income { get; private set; }
    public double Expenses { get; private set; }
    public double Losses { get; private set; }
    public double Balance => Income - Expenses;

    public void AddSamokat(Samokat samokat)
    {
        ArgumentNullException.ThrowIfNull(samokat);
        EnsureNotInStock(samokat.Id);
        SamokatsFromChina.Add(samokat);
        Expenses += samokat.GetCost();
    }

    public void AddEngine(Engine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        Engines.Add(engine);
        Expenses += engine.Cost;
    }

    public void AddBattery(Battery battery)
    {
        ArgumentNullException.ThrowIfNull(battery);
        Batteries.Add(battery);
        Expenses += battery.Cost;
    }

    public void AddWheel(Wheel wheel)
    {
        ArgumentNullException.ThrowIfNull(wheel);
        Wheels.Add(wheel);
        Expenses += wheel.Cost;
    }

    public SuperSamokat MakeTuning(
        Samokat samokat,
        bool headlights = false,
        bool trunk = false,
        bool cuteStickers = false)
    {
        EnsureUntunedScooter(samokat);

        var tunedSamokat = SuperSamokat.Create(samokat);
        var requestedAddOns = (headlights ? 1 : 0) + (trunk ? 1 : 0) + (cuteStickers ? 1 : 0);
        if (requestedAddOns > tunedSamokat.AvailableAddOnSlots)
            throw new InvalidOperationException($"Для самоката {samokat.Id} недостаточно места для выбранных аксессуаров.");

        if (headlights) tunedSamokat.AddHeadlights();
        if (trunk) tunedSamokat.AddTrunk();
        if (cuteStickers) tunedSamokat.AddCuteStickers();

        var availableEngines = Engines.ToList();
        var availableBatteries = Batteries.ToList();
        var consumedEngines = new List<Engine>();
        var consumedBatteries = new List<Battery>();

        while (tunedSamokat.AvailableAddOnSlots > 0 && availableEngines.Count > 0)
        {
            var engine = availableEngines[0];
            availableEngines.RemoveAt(0);
            tunedSamokat.AddExtraEngine(engine);
            consumedEngines.Add(engine);
        }

        while (tunedSamokat.AvailableAddOnSlots > 0 && availableBatteries.Count > 0)
        {
            var battery = availableBatteries[0];
            availableBatteries.RemoveAt(0);
            tunedSamokat.AddExtraBattery(battery);
            consumedBatteries.Add(battery);
        }

        CommitTuning(samokat, tunedSamokat, consumedEngines, consumedBatteries);
        return tunedSamokat;
    }

    public SuperSamokat MakeTuningAutomatically(Samokat samokat, CustomerType customerType)
    {
        EnsureUntunedScooter(samokat);
        if (!Enum.IsDefined(customerType))
            throw new InvalidDataException("Неизвестный тип покупателя!");

        var tunedSamokat = SuperSamokat.Create(samokat);
        var requiredWheelType = customerType switch
        {
            CustomerType.Rich => WheelType.LightAlloy,
            CustomerType.Courier => WheelType.AllTerrain,
            _ => (WheelType?)null
        };
        Wheel? replacementWheel = null;
        if (requiredWheelType.HasValue && tunedSamokat.Wheel.Type != requiredWheelType.Value)
        {
            replacementWheel = Wheels.FirstOrDefault(wheel => wheel.Type == requiredWheelType.Value);
            if (replacementWheel == null)
                throw new InvalidOperationException($"На складе нет колес типа {requiredWheelType.Value}.");
            tunedSamokat.ReplaceWheel(replacementWheel);
        }

        var consumedEngines = new List<Engine>();
        Engine? reusableEngine = null;
        if (customerType == CustomerType.Courier)
        {
            tunedSamokat.AddTrunk();
        }
        else if (customerType == CustomerType.AnimeFan)
        {
            tunedSamokat.AddCuteStickers();
        }
        else if (customerType == CustomerType.Racer)
        {
            var availableEngines = Engines.ToList();
            var fasterReplacement = availableEngines
                .Where(engine => engine.Power > tunedSamokat.Engine.Power)
                .Where(engine => tunedSamokat.Mass - tunedSamokat.Engine.Mass + engine.Mass > 0)
                .Where(engine => engine.Power /
                    (tunedSamokat.Mass - tunedSamokat.Engine.Mass + engine.Mass) >
                    tunedSamokat.MotorPower / tunedSamokat.Mass)
                .OrderByDescending(engine => engine.Power /
                    (tunedSamokat.Mass - tunedSamokat.Engine.Mass + engine.Mass))
                .FirstOrDefault();
            if (fasterReplacement != null)
            {
                availableEngines.Remove(fasterReplacement);
                reusableEngine = tunedSamokat.ReplaceEngine(fasterReplacement);
                consumedEngines.Add(fasterReplacement);
            }

            while (tunedSamokat.AvailableAddOnSlots > 0)
            {
                var fasterExtra = availableEngines
                    .Where(engine => (tunedSamokat.MotorPower + engine.Power) /
                        (tunedSamokat.Mass + engine.Mass) >
                        tunedSamokat.MotorPower / tunedSamokat.Mass)
                    .OrderByDescending(engine => (tunedSamokat.MotorPower + engine.Power) /
                        (tunedSamokat.Mass + engine.Mass))
                    .FirstOrDefault();
                if (fasterExtra == null)
                    break;
                availableEngines.Remove(fasterExtra);
                tunedSamokat.AddExtraEngine(fasterExtra);
                consumedEngines.Add(fasterExtra);
            }
        }

        CommitTuning(samokat, tunedSamokat, consumedEngines, []);
        if (replacementWheel != null)
        {
            Wheels.Remove(replacementWheel);
            Wheels.Add(samokat.Wheel);
        }
        if (reusableEngine != null)
            Engines.Add(reusableEngine);

        return tunedSamokat;
    }

    public int TechnicalControl()
    {
        var rejected = 0;
        foreach (var samokat in SamokatWithTuning.Where(item => item.Speed < 10).ToList())
        {
            SamokatWithTuning.Remove(samokat);
            Losses += samokat.GetCost();
            rejected++;
        }

        return rejected;
    }

    public Samokat Sell(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        if (customer.Samokat != null)
            throw new InvalidOperationException("Покупатель уже приобрел самокат.");

        var availableSamokats = SamokatsFromChina.Cast<Samokat>()
            .Concat(SamokatWithTuning)
            .Where(samokat => customer.License || samokat.MotorPower <= 750)
            .Where(samokat => MatchesPreferences(samokat, customer.Type));
        var selected = customer.Type switch
        {
            CustomerType.Rich => availableSamokats.OrderByDescending(item => item.GetCost()).FirstOrDefault(),
            CustomerType.WeakRider => availableSamokats.OrderBy(item => item.Mass).FirstOrDefault(),
            CustomerType.Courier => availableSamokats.OrderBy(item => item.GetCost()).FirstOrDefault(),
            CustomerType.Racer => availableSamokats.OrderByDescending(item => item.Speed).FirstOrDefault(),
            _ => availableSamokats.OrderBy(item => item.GetCost()).FirstOrDefault()
        };

        if (selected == null)
            throw new InvalidOperationException("Нет подходящего самоката в наличии.");

        SamokatsFromChina.RemoveAll(item => item.Id == selected.Id);
        SamokatWithTuning.RemoveAll(item => item.Id == selected.Id);
        customer.CompletePurchase(selected);
        Income += selected.GetCost();
        return selected;
    }

    public string GetBalanceReport()
    {
        return $"Доходы: {Income:F2} руб.\n" +
               $"Расходы: {Expenses:F2} руб.\n" +
               $"Убытки (в составе расходов): {Losses:F2} руб.\n" +
               $"Баланс: {Balance:F2} руб.";
    }

    private static bool MatchesPreferences(Samokat samokat, CustomerType customerType)
    {
        return customerType switch
        {
            CustomerType.WeakRider => samokat.Mass <= 30,
            CustomerType.Rich => samokat.Wheel.Type == WheelType.LightAlloy,
            CustomerType.Courier => samokat.Wheel.Type == WheelType.AllTerrain &&
                                    samokat is SuperSamokat { Trunk: true },
            CustomerType.AnimeFan => samokat is SuperSamokat { CuteStickers: true },
            _ => true
        };
    }

    private void EnsureUntunedScooter(Samokat samokat)
    {
        ArgumentNullException.ThrowIfNull(samokat);
        if (!SamokatsFromChina.Contains(samokat))
            throw new InvalidOperationException("Для тюнинга выберите самокат без тюнинга из склада.");
    }

    private void CommitTuning(
        Samokat samokat,
        SuperSamokat tunedSamokat,
        IEnumerable<Engine> consumedEngines,
        IEnumerable<Battery> consumedBatteries)
    {
        SamokatsFromChina.Remove(samokat);
        SamokatWithTuning.Add(tunedSamokat);
        foreach (var engine in consumedEngines)
            Engines.Remove(engine);
        foreach (var battery in consumedBatteries)
            Batteries.Remove(battery);
    }

    private void EnsureNotInStock(Guid id)
    {
        if (SamokatsFromChina.Any(item => item.Id == id) ||
            SamokatWithTuning.Any(item => item.Id == id))
            throw new InvalidOperationException("Этот самокат уже находится в наличии.");
    }

}
