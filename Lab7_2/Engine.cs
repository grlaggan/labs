using System;

namespace education_sharp.Lab7_2;

public class Engine
{
    private static readonly IReadOnlyList<int> PermittedValues = [250, 500, 750];
    public Guid Id { get; }
    public int Power { get; private set; }
    public double Cost { get; private set; }
    public double Mass { get; private set; }

    private Engine(int power, double cost, double mass)
    {
        Id = Guid.NewGuid();
        Power = power;
        Cost = cost;
        Mass = mass;
    }
    
    public static Engine Create(int power, double cost, double mass)
    {
        if (!PermittedValues.Contains(power))
            throw new InvalidDataException("Недопустимое значение мощности!");
        if (!double.IsFinite(cost) || cost < 0)
            throw new InvalidDataException("Цена должна быть неотрицательным числом!");
        if (!double.IsFinite(mass) || mass < 0)
            throw new InvalidDataException("Масса должна быть неотрицательным числом!");

        return new Engine(power, cost, mass);
    }
}
