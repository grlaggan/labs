namespace education_sharp;

public abstract class AbstractWizard
{
    protected AbstractWizard(double damage, double health)
    {
        if (damage <= 0 || health <= 0)
        {
            throw new InvalidDataException("Урон и здоровье не могут быть по умолчанию <= 0!");
        }
        
        Damage = damage;
        Health = health;
    }

    protected double Damage { get; set; }
    protected double Health { get; set; }
    public double CurrentDamage => Damage;
    public double CurrentHealth => Health;
    public abstract Element GetElement();
    protected abstract string AttackMessage();
    public abstract void Train();

    public bool Attack(AbstractWizard enemy)
    {
        return enemy.GetDamage(Damage);
    }

    public string GetAttackMessage() => AttackMessage();

    private bool GetDamage(double damage)
    {
        Health -= damage;
        return Health <= 0;
    }
    public abstract bool UseUltimate(AbstractWizard enemy);
}