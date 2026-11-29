namespace education_sharp.Lab6_2;

public sealed class FireWizard : AbstractWizard
{
    public FireWizard(double damage, double health) : base(damage, health)
    {
    }

    public override Element GetElement() => Element.Fire;

    protected override string AttackMessage() => "ФАЕРБОЛ";

    public override void Train()
    {
        Damage *= Math.E;
    }

    public override bool UseUltimate(AbstractWizard enemy)
    {
        return enemy is MetalWizard;
    }
}