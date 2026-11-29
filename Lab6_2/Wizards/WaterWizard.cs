namespace education_sharp.Lab6_2;

public sealed class WaterWizard : AbstractWizard
{
    public WaterWizard(double damage, double health) : base(damage, health)
    {
    }

    public override Element GetElement() => Element.Water;

    protected override string AttackMessage() => "МОКРЫЙ ДОЖДЬ";

    public override void Train()
    {
        Damage *= 1.2;
        Health *= 1.2;
    }

    public override bool UseUltimate(AbstractWizard enemy)
    {
        return enemy is FireWizard;
    }
}