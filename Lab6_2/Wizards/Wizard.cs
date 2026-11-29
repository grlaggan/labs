namespace education_sharp.Lab6_2;

public class Wizard : AbstractWizard
{
    public Wizard(double damage, double health) : base(damage, health)
    {
    }

    public override Element GetElement() => Element.Nothing;

    protected override string AttackMessage() => "ШАРОВАЯ МОЛНИЯ";

    public override void Train()
    {
        Damage *= 1.2;
        Health *= 1.2;
    }

    public override bool UseUltimate(AbstractWizard enemy)
    {
        return false;
    }
}