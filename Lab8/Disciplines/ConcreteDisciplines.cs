namespace education_sharp.Lab8.Disciplines;

public sealed class ProgrammingDiscipline : Discipline, IHaveFinalControll
{
    private ProgrammingDiscipline(string name, int passingScore) : base(name)
    {
        PassingScore = passingScore;
    }

    public int PassingScore { get; }

    public static ProgrammingDiscipline Create(string name, int passingScore)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ValidatePassingScore(passingScore);

        return new ProgrammingDiscipline(name, passingScore);
    }

    private static void ValidatePassingScore(int passingScore)
    {
        if (passingScore is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(passingScore), "Проходной балл должен быть от 1 до 100.");
        }
    }
}

public sealed class HistoryDiscipline : Discipline, IHavePractice, IHaveFinalControll
{
    private HistoryDiscipline(string name, int practiceCount, int passingScore) : base(name)
    {
        PracticeCount = practiceCount;
        PassingScore = passingScore;
    }

    public int PracticeCount { get; }
    public int PassingScore { get; }

    public static HistoryDiscipline Create(string name, int practiceCount, int passingScore)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(practiceCount);
        ValidatePassingScore(passingScore);

        return new HistoryDiscipline(name, practiceCount, passingScore);
    }

    private static void ValidatePassingScore(int passingScore)
    {
        if (passingScore is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(passingScore), "Проходной балл должен быть от 1 до 100.");
        }
    }
}

public sealed class MathematicalAnalysisDiscipline : Discipline, IHaveAngryTeacher
{
    private MathematicalAnalysisDiscipline(string name) : base(name)
    {
    }

    public static MathematicalAnalysisDiscipline Create(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new MathematicalAnalysisDiscipline(name);
    }
}
