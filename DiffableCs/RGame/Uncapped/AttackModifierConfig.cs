namespace Uncapped;

public class AttackModifierConfig
{
	public AttributeModifierType DamageModifierType; //Field offset: 0x10
	public float DamageModifierValue; //Field offset: 0x14
	public LabelFilter AttackLabelFilter; //Field offset: 0x18
	public LabelFilter TargetLabelFilter; //Field offset: 0x20
	public IntKey<AttackModifier> Key; //Field offset: 0x28

	public AttackModifierConfig() { }

	public void FromProto(AttackModifierConfig attackModifierConfig) { }

}

