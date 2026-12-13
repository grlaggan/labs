namespace education_sharp.Lab9;

public abstract class Planet
{
    public string Name { get; }

    protected Planet(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}

public interface IHaveAngryResidents
{
}

public interface IRequireSamples
{
    int RequiredSamples { get; }
}

public interface IRequireSurvivalTest
{
    int RequiredSurvivalScore { get; }
}
