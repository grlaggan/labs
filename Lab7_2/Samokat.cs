using System;
namespace education_sharp.Lab7_2;

public class Samokat
{
    public Guid Id { get; }
    public Engine Engine { get; protected set; }
    public Battery Battery { get; protected set; }
    public Wheel Wheel { get; protected set; }
    public Base Base { get; }
    public double Mass { get; protected set; }
    public double Speed { get; protected set; }
    public double Range { get; protected set; }
    public int MotorPower { get; protected set; }
    public int BatteryCapacity { get; protected set; }

    protected Samokat(Engine engine, Battery battery, Wheel wheel, Base @base)
    {
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(battery);
        ArgumentNullException.ThrowIfNull(wheel);
        ArgumentNullException.ThrowIfNull(@base);

        Id = @base.Id;
        Engine = engine;
        Battery = battery;
        Wheel = wheel;
        Base = @base;
        RecalculateCharacteristics();
    }

    public static Samokat Create(Engine engine, Battery battery, Wheel wheel, Base @base)
    {
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(battery);
        ArgumentNullException.ThrowIfNull(wheel);
        ArgumentNullException.ThrowIfNull(@base);
        return new Samokat(engine, battery, wheel, @base);
    }

    protected void RecalculateCharacteristics(double additionalMass = 0, int additionalPower = 0, int additionalCapacity = 0)
    {
        MotorPower = Engine.Power + additionalPower;
        BatteryCapacity = Battery.Capacity + additionalCapacity;
        Mass = Engine.Mass + Battery.Mass + Wheel.Mass + Base.Mass + additionalMass;
        if (!double.IsFinite(Mass) || Mass <= 0)
            throw new InvalidDataException("Общая масса самоката должна быть больше нуля.");
        Speed = MotorPower * 10.0 / Mass;
        Range = BatteryCapacity * 10.0 / Mass;
    }

    public virtual double GetCost()
    {
        return Engine.Cost + Battery.Cost + Wheel.Cost + Base.Cost;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Самокат {Id}:\n" +
                          $"Двигатель: {MotorPower} Вт, {Engine.Cost} руб., {Engine.Mass} кг.\n" +
                          $"Аккумулятор: {BatteryCapacity} Вт·ч, {Battery.Cost} руб., {Battery.Mass} кг.\n" +
                          $"Колесо: {Wheel.Type}, {Wheel.Cost} руб., {Wheel.Mass} кг.\n" +
                          $"Основание: {Base.Cost} руб., {Base.Mass} кг.\n" +
                          $"Масса: {Mass} кг.\n" +
                          $"Скорость: {Speed:F2} км/ч.\n" +
                          $"Запас хода: {Range:F2} км.\n" +
                          $"Стоимость: {GetCost()} руб.");
    }
}
