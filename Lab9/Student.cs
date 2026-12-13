namespace education_sharp.Lab9;

public sealed class Student
{
    public string Name { get; }
    public int SamplesCollected { get; }
    public int SurvivalTestScore { get; }

    public Student(string name, int samplesCollected, int survivalTestScore)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(samplesCollected);
        if (survivalTestScore is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(survivalTestScore),
                "Результат теста должен быть от 0 до 100.");
        }

        Name = name;
        SamplesCollected = samplesCollected;
        SurvivalTestScore = survivalTestScore;
    }

    public string Check(Planet planet)
    {
        ArgumentNullException.ThrowIfNull(planet);

        if (planet is IHaveAngryResidents)
        {
            return "На этой планете живут агрессивные жители, миссия невозможна!";
        }

        List<string> unmetRequirements = [];

        if (planet is IRequireSamples samplesRequirement
            && SamplesCollected < samplesRequirement.RequiredSamples)
        {
            unmetRequirements.Add(
                $"Не собрал нужное количество образцов ({SamplesCollected}/{samplesRequirement.RequiredSamples}).");
        }

        if (planet is IRequireSurvivalTest survivalRequirement
            && SurvivalTestScore < survivalRequirement.RequiredSurvivalScore)
        {
            unmetRequirements.Add(
                $"Не прошёл тест на выживание ({SurvivalTestScore}/{survivalRequirement.RequiredSurvivalScore}).");
        }

        return unmetRequirements.Count == 0
            ? "Готов к миссии!"
            : string.Join(" ", unmetRequirements);
    }
}
