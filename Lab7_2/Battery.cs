using System;

namespace education_sharp.Lab7_2;

public class Battery
{
    private static readonly IReadOnlyList<int> PermittedCapacities = [1000, 2000];
    public int Capacity { get; private set; }
    public double Cost { get; private set; }
    public double Mass { get; private set; }

    private Battery(int capacity, double cost, double mass)
    {
        Capacity = capacity;
        Cost = cost;
        Mass = mass;
    }

    public static Battery Create(int capacity, double cost, double mass)
    {
        if (!PermittedCapacities.Contains(capacity))
            throw new InvalidDataException("Недопустимое значение емкости!");
        if (!double.IsFinite(cost) || cost < 0)
            throw new InvalidDataException("Цена должна быть неотрицательным числом!");
        if (!double.IsFinite(mass) || mass < 0)
            throw new InvalidDataException("Масса должна быть неотрицательным числом!");
        return new Battery(capacity, cost, mass);
    }
}
