using System;
namespace education_sharp.Lab7_2;

public class SuperSamokat : Samokat
{
    public bool Headlights { get; private set; }
    public bool Trunk { get; private set; }
    public bool CuteStickers { get; private set; }
    public List<Engine> ExtraEngines { get; private set; } = [];
    public List<Battery> ExtraBatteries { get; private set; } = [];
    public int UsedAddOnSlots =>
        ExtraEngines.Count + ExtraBatteries.Count + (Headlights ? 1 : 0) +
        (Trunk ? 1 : 0) + (CuteStickers ? 1 : 0);
    public int AvailableAddOnSlots => Math.Max(0, Base.AddOnCapacity - UsedAddOnSlots);

    public new static SuperSamokat Create(Engine engine, Battery battery, Wheel wheel, Base @base)
    {
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(battery);
        ArgumentNullException.ThrowIfNull(wheel);
        ArgumentNullException.ThrowIfNull(@base);
        return new SuperSamokat(engine, battery, wheel, @base);
    }

    public static SuperSamokat Create(Samokat samokat)
    {
        ArgumentNullException.ThrowIfNull(samokat);
        return new SuperSamokat(samokat);
    }

    protected SuperSamokat(Engine engine, Battery battery, Wheel wheel, Base @base) : base(engine, battery, wheel, @base)
    {
    }

    private SuperSamokat(Samokat samokat)
        : base(
            (samokat ?? throw new InvalidDataException("Самокат не может быть null!")).Engine,
            samokat.Battery,
            samokat.Wheel,
            samokat.Base)
    { 
    }

    public void AddHeadlights()
    {
        EnsureAddOnCapacity(Headlights);
        Headlights = true;
    }

    public void AddTrunk()
    {
        EnsureAddOnCapacity(Trunk);
        Trunk = true;
    }

    public void AddCuteStickers()
    {
        EnsureAddOnCapacity(CuteStickers);
        CuteStickers = true;
    }

    public void AddExtraEngine(Engine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        EnsureAddOnCapacity();
        ExtraEngines.Add(engine);
        Recalculate();
    }

    public void AddExtraEngines(List<Engine> engines)
    {
        ArgumentNullException.ThrowIfNull(engines);
        if (engines.Any(engine => engine == null))
            throw new InvalidDataException("Список не должен содержать пустые двигатели!");
        EnsureAddOnCapacity(engines.Count);
        ExtraEngines.AddRange(engines);
        Recalculate();
    }

    public void AddExtraBatteries(List<Battery> batteries)
    {
        ArgumentNullException.ThrowIfNull(batteries);
        if (batteries.Any(battery => battery == null))
            throw new InvalidDataException("Список не должен содержать пустые аккумуляторы!");
        EnsureAddOnCapacity(batteries.Count);
        ExtraBatteries.AddRange(batteries);
        Recalculate();
    }

    public void AddExtraBattery(Battery battery)
    {
        ArgumentNullException.ThrowIfNull(battery);
        EnsureAddOnCapacity();
        ExtraBatteries.Add(battery);
        Recalculate();
    }

    public Wheel ReplaceWheel(Wheel wheel)
    {
        ArgumentNullException.ThrowIfNull(wheel);
        var removedWheel = Wheel;
        Wheel = wheel;
        try
        {
            Recalculate();
        }
        catch
        {
            Wheel = removedWheel;
            Recalculate();
            throw;
        }
        return removedWheel;
    }

    public Engine ReplaceEngine(Engine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        var removedEngine = Engine;
        Engine = engine;
        try
        {
            Recalculate();
        }
        catch
        {
            Engine = removedEngine;
            Recalculate();
            throw;
        }
        return removedEngine;
    }

    public Battery ReplaceBattery(Battery battery)
    {
        ArgumentNullException.ThrowIfNull(battery);
        var removedBattery = Battery;
        Battery = battery;
        try
        {
            Recalculate();
        }
        catch
        {
            Battery = removedBattery;
            Recalculate();
            throw;
        }
        return removedBattery;
    }

    public override double GetCost()
    {
        return base.GetCost() + ExtraEngines.Sum(engine => engine.Cost) +
               ExtraBatteries.Sum(battery => battery.Cost);
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Фары: {(Headlights ? "есть" : "нет")}; " +
                          $"багажник: {(Trunk ? "есть" : "нет")}; " +
                          $"наклейки: {(CuteStickers ? "есть" : "нет")}.");
    }

    private void EnsureAddOnCapacity(bool alreadyInstalled = false)
    {
        EnsureAddOnCapacity(alreadyInstalled ? 0 : 1);
    }

    private void EnsureAddOnCapacity(int requestedSlots)
    {
        if (requestedSlots < 0 || requestedSlots > AvailableAddOnSlots)
            throw new InvalidOperationException("Превышена вместимость основания для дополнительных элементов.");
    }

    private void Recalculate()
    {
        RecalculateCharacteristics(
            ExtraEngines.Sum(engine => engine.Mass) + ExtraBatteries.Sum(battery => battery.Mass),
            ExtraEngines.Sum(engine => engine.Power),
            ExtraBatteries.Sum(battery => battery.Capacity));
    }
}
