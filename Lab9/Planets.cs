namespace education_sharp.Lab9;

public sealed class Mars : Planet, IRequireSamples, IRequireSurvivalTest
{
    public int RequiredSamples => 3;
    public int RequiredSurvivalScore => 70;

    public Mars() : base("Марс")
    {
    }
}

public sealed class Venus : Planet, IHaveAngryResidents
{
    public Venus() : base("Венера")
    {
    }
}

public sealed class Mercury : Planet, IRequireSurvivalTest, IHaveAngryResidents
{
    public int RequiredSurvivalScore => 80;

    public Mercury() : base("Меркурий")
    {
    }
}

public sealed class Jupiter : Planet, IRequireSamples
{
    public int RequiredSamples => 5;

    public Jupiter() : base("Юпитер")
    {
    }
}
