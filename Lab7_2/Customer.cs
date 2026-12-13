using System;
namespace education_sharp.Lab7_2;

public enum CustomerType
{
    PoorStudent,
    WeakRider,
    Rich,
    Courier,
    AnimeFan,
    Racer,
    Prickly = WeakRider,
    Courer = Courier,
    Driver = Racer,
}

public class Customer
{
    public string FIO { get; }
    public bool License { get; }
    public CustomerType Type { get; }
    public Samokat? Samokat { get; private set; }

    private Customer(string fio, bool license, CustomerType type)
    {
        FIO = fio;
        License = license;
        Type = type;
    }

    public static Customer Create(string fio, bool license, CustomerType type)
    {
        if (string.IsNullOrWhiteSpace(fio))
            throw new InvalidDataException("ФИО не может быть пустым!");
        if (!Enum.IsDefined(type))
            throw new InvalidDataException("Неизвестный тип покупателя!");
        return new Customer(fio, license, type);
    }

    internal void CompletePurchase(Samokat samokat)
    {
        ArgumentNullException.ThrowIfNull(samokat);
        if (Samokat != null)
            throw new InvalidOperationException("Покупатель уже приобрел самокат.");
        Samokat = samokat;
    }
}
