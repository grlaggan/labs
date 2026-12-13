namespace education_sharp.Lab8.Disciplines;

public abstract class Discipline
{
    protected Discipline(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public string Name { get; }

    public string Check(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        
        if (this is IHaveAngryTeacher)
        {
            return "Автомат невозможен: преподаватель не ставит автоматы.";
        }

        var completedPractices = student.GetPracticeCount(this);
        if (this is IHavePractice && this is IHaveFinalControll)
        {
            
            if (completedPractices < ((this as IHavePractice)!).PracticeCount)
            {
                return $"Автомат не получен: сдано практик {completedPractices} из {((this as IHavePractice)!).PracticeCount}, к тесту студент не допущен.";
            }
            
            if (!student.TryGetFinalTestScore(this, out var score))
            {
                return $"Все практики сданы ({completedPractices}/{((this as IHavePractice)!).PracticeCount}), но финальный тест не сдан.";
            }
            
            return score >= ((this as IHaveFinalControll)!).PassingScore
                ? $"Автомат получен: тест сдан на {score} баллов (проходной балл — {((this as IHaveFinalControll)!).PassingScore})."
                : $"Автомат не получен: {score} баллов, для зачёта нужно не менее {((this as IHaveFinalControll)!).PassingScore}.";
        }

        throw new InvalidDataException();
    }
}