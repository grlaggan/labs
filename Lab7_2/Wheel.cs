using System;

namespace education_sharp.Lab7_2;

public enum WheelType
{
    Standart,
    LightAlloy,
    AllTerrain,
}

public class Wheel
{
    public WheelType Type { get; }
    public double Cost { get; private set; }
    public double Mass { get; private set; }

    private Wheel(double cost, double weight, WheelType type)
    {
        Type = type;
        Cost = cost;
        Mass = weight;
    }

    public static Wheel Create(double cost, double weight, WheelType type = WheelType.Standart)
    {
        if (!double.IsFinite(cost) || cost < 0)
            throw new InvalidDataException("Цена должна быть неотрицательным числом!");
        if (!double.IsFinite(weight) || weight < 0)
            throw new InvalidDataException("Масса должна быть неотрицательным числом!");
        if (!Enum.IsDefined(type))
            throw new InvalidDataException("Неизвестный тип колеса!");

        return new Wheel(cost, weight, type);
    }
}
