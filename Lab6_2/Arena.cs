namespace education_sharp;

public class Arena
{
    public Arena(List<AbstractWizard> alliesWizards, List<AbstractWizard> enemyWizards)
    {
        if (alliesWizards.Count != 2 || enemyWizards.Count != 2)
        {
            throw new InvalidDataException("С каждой стороны должно быть по 2 мага!");
        }
        
        AllieseWizards = alliesWizards;
        EnemyWizards = enemyWizards;
    }

    public List<AbstractWizard> AllieseWizards { get; private set; }
    public List<AbstractWizard> EnemyWizards { get; private set; }

    public void Fight()
    {
        int lastWizardNumber = 4;
        bool isFirstAlliesStep = true;
        bool isFirstEnemyStep = true;

        while (AllieseWizards.Count > 0 && EnemyWizards.Count > 0)
        {
            if (isFirstAlliesStep)
            {
                var allieseWizard = AllieseWizards[0];
                var enemyWizard = EnemyWizards[Math.Min(0, EnemyWizards.Count - 1)];

                bool isKilled = allieseWizard.UseUltimate(enemyWizard);
                isFirstAlliesStep = false;
                PrintSpecialAbility(true, 1, allieseWizard, isKilled);
                if (isKilled)
                {
                    EnemyWizards.RemoveAt(0);
                }
                continue;
            }

            if (isFirstEnemyStep)
            {
                var enemyWizard = EnemyWizards[0];
                var allieseWizard = AllieseWizards[Math.Min(0, AllieseWizards.Count - 1)];

                bool isKilled = enemyWizard.UseUltimate(allieseWizard);
                isFirstEnemyStep = false;
                PrintSpecialAbility(false, 1, enemyWizard, isKilled);
                if (isKilled)
                {
                    AllieseWizards.RemoveAt(0);
                }
                continue;
            }

            int currentWizardNumber = lastWizardNumber % 4 + 1;

            if (currentWizardNumber <= 2)
            {
                int wizardIndex = Math.Min(currentWizardNumber - 1, AllieseWizards.Count - 1);
                int targetIndex = Math.Min(currentWizardNumber - 1, EnemyWizards.Count - 1);
                
                var allieseWizard = AllieseWizards[wizardIndex];
                var enemyWizard = EnemyWizards[targetIndex];
                
                bool isKilled = allieseWizard.Attack(enemyWizard);
                PrintAttack(true, currentWizardNumber, allieseWizard, enemyWizard, isKilled);
                if (isKilled)
                {
                    EnemyWizards.RemoveAt(targetIndex);
                }
            }
            else
            {
                int wizardIndex = Math.Min(currentWizardNumber - 3, EnemyWizards.Count - 1);
                int targetIndex = Math.Min(currentWizardNumber - 3, AllieseWizards.Count - 1);
                var enemyWizard = EnemyWizards[wizardIndex];
                var allieseWizard = AllieseWizards[targetIndex];

                bool isKilled = enemyWizard.Attack(allieseWizard);
                PrintAttack(false, currentWizardNumber, enemyWizard, allieseWizard, isKilled);
                if (isKilled)
                {
                    AllieseWizards.RemoveAt(targetIndex);
                }
            }

            lastWizardNumber = currentWizardNumber;
        }
    }

    private static void PrintSpecialAbility(
        bool isAllies,
        int wizardNumber,
        AbstractWizard wizard,
        bool isKilled)
    {
        string wizardName = GetWizardName(isAllies, wizardNumber, wizard);
        Console.WriteLine($"{wizardName} использует специальную способность!!!");
        if (isKilled)
        {
            Console.WriteLine("И эта способность уничтожает одного из вражеских магов!!!");
        }
        else
        {
            Console.WriteLine("И эта способность не наносит врагу никакого урона!!!");
        }
    }

    private static void PrintAttack(
        bool isAllies,
        int wizardNumber,
        AbstractWizard attacker,
        AbstractWizard target,
        bool isKilled)
    {
        string attackerName = GetWizardName(isAllies, wizardNumber, attacker);
        string targetName = GetWizardName(!isAllies, wizardNumber, target);

        if (isKilled)
        {
            Console.WriteLine(
                $"{attackerName} использует навык {attacker.GetAttackMessage()}!!! " +
                $"и наносит {attacker.CurrentDamage:0.##} урона по {targetName} " +
                "и убивает его!!!");
            return;
        }

        Console.WriteLine(
            $"{attackerName} использует навык {attacker.GetAttackMessage()}!!! " +
            $"и наносит {attacker.CurrentDamage:0.##} урона по {targetName} " +
            $"и оставляет ему {target.CurrentHealth:0.##} HP");
    }

    private static string GetWizardName(
        bool isAllies,
        int wizardNumber,
        AbstractWizard wizard)
    {
        string ordinal = wizardNumber % 2 == 1 ? "первый" : "второй";
        return isAllies
            ? $"Ваш {GetStringElement(wizard.GetElement())} {ordinal} маг"
            : $"Злой грязный {ordinal} маг";
    }

    private static string GetStringElement(Element element)
    {
        return element switch
        {
            Element.Nothing => "обычный",
            Element.Fire => "огненный",
            Element.Earth => "земляной",
            Element.Metal => "металлический",
            Element.Water => "водный",
            Element.Wood => "деревянный",
            _ => throw new InvalidDataException("Элемента не существует!")
        };
    }
}