using System;

namespace education_sharp.Lab7_2;

public enum BaseType
{
    Light,
    Mid,
    Heavy,
}

public class Base
{
    public Guid Id { get; }
    public BaseType Type { get; }
    public int AddOnCapacity => Type switch
    {
        BaseType.Light => 1,
        BaseType.Mid => 2,
        BaseType.Heavy => int.MaxValue,
        _ => throw new InvalidDataException("Неизвестный тип основания!")
    };
    public double Cost { get; private set; }
    public double Mass { get; private set; }

    private Base(double cost, double mass, BaseType baseType)
    {
        Id = Guid.NewGuid();
        Type = baseType;
        Cost = cost;
        Mass = mass;
    }

    public static Base Create(double cost, double mass, BaseType baseType)
    {
        if (!double.IsFinite(cost) || cost < 0)
            throw new InvalidDataException("Цена должна быть неотрицательным числом!");
        if (!double.IsFinite(mass) || mass < 0)
            throw new InvalidDataException("Масса должна быть неотрицательным числом!");
        if (!Enum.IsDefined(baseType))
            throw new InvalidDataException("Неизвестный тип основания!");

        return new Base(cost, mass, baseType);
    }
}
