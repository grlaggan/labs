namespace education_sharp.Lab6_2;

public sealed class WoodWizard : AbstractWizard
{
    public WoodWizard(double damage, double health) : base(damage, health)
    {
    }

    public override Element GetElement() => Element.Wood;

    protected override string AttackMessage() => "ПЕНЬКИ";

    public override void Train() { }
    public override bool UseUltimate(AbstractWizard enemy)
    {
        return enemy is EarthWizard;
    }
}