namespace education_sharp.Lab6_2;

public sealed class EarthWizard : AbstractWizard
{
    public EarthWizard(double damage, double health) : base(damage, health)
    {
    }

    public override Element GetElement() => Element.Earth;

    protected override string AttackMessage() => "КИРПИЧ";

    public override void Train()
    {
        Damage *= 1.33;
        Health *= 1.33;
    }

    public override bool UseUltimate(AbstractWizard enemy)
    {
        return enemy is WaterWizard;
    }
}