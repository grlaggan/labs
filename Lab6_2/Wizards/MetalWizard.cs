namespace education_sharp.Lab6_2;

public sealed class MetalWizard : AbstractWizard
{
    public MetalWizard(double damage, double health) : base(damage, health)
    {
    }

    public override Element GetElement() => Element.Metal;

    protected override string AttackMessage() => "НАКОВАЛЬНЯ";

    public override void Train()
    {
        Health *= Math.E;
    }

    public override bool UseUltimate(AbstractWizard enemy)
    {
        return enemy is WoodWizard;
    }
}