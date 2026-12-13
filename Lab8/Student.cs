namespace education_sharp.Lab8;

public class Student
{
    private readonly Dictionary<Disciplines.Discipline, int> _practiceWorks = new();
    private readonly Dictionary<Disciplines.Discipline, int> _finalTestScores = new();

    public string FirstName { get; }
    public string LastName { get; }
    public string FullName => $"{FirstName} {LastName}";

    public IReadOnlyDictionary<Disciplines.Discipline, int> PracticeWorks => _practiceWorks;
    public IReadOnlyDictionary<Disciplines.Discipline, int> FinalTestScores => _finalTestScores;

    private Student(string firstName, string lastName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        FirstName = firstName;
        LastName = lastName;
    }

    public static Student Create(string firstName, string lastName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        return new Student(firstName, lastName);
    }

    public void SetPracticeCount(Disciplines.Discipline discipline, int count)
    {
        ArgumentNullException.ThrowIfNull(discipline);
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        _practiceWorks[discipline] = count;
    }

    public int GetPracticeCount(Disciplines.Discipline discipline)
    {
        ArgumentNullException.ThrowIfNull(discipline);
        return _practiceWorks.GetValueOrDefault(discipline);
    }

    public void SetFinalTestScore(Disciplines.Discipline discipline, int score)
    {
        ArgumentNullException.ThrowIfNull(discipline);
        if (score is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(score), "Оценка должна быть от 0 до 100.");
        }

        _finalTestScores[discipline] = score;
    }

    public bool TryGetFinalTestScore(Disciplines.Discipline discipline, out int score)
    {
        ArgumentNullException.ThrowIfNull(discipline);
        return _finalTestScores.TryGetValue(discipline, out score);
    }
}