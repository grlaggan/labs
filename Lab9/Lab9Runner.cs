namespace education_sharp.Lab9;

public static class Lab9Runner
{
    public static void Run()
    {
        Planet[] planets =
        [
            new Mars(),
            new Venus(),
            new Mercury(),
            new Jupiter()
        ];

        Student[] students =
        [
            new Student("Иван Космонавтов", samplesCollected: 5, survivalTestScore: 90),
            new Student("Анна Звёздная", samplesCollected: 2, survivalTestScore: 60),
            new Student("Кирилл Галактионов", samplesCollected: 4, survivalTestScore: 85)
        ];

        foreach (var planet in planets)
        {
            Console.WriteLine(planet.Name);
            Console.WriteLine(new string('=', planet.Name.Length));

            if (planet is IHaveAngryResidents)
            {
                Console.WriteLine(students[0].Check(planet));
            }
            else
            {
                foreach (var student in students)
                {
                    Console.WriteLine($"{student.Name}: {student.Check(planet)}");
                }
            }

            Console.WriteLine();
        }
    }
}
