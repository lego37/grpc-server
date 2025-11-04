namespace Uncapped;

public class StatusEffect : IntegerElement<StatusEffect, StatusEffectTable>
{
	[SerializeField]
	private StatusEffectDefinition _definition; //Field offset: 0x18

	public StatusEffectDefinition Definition
	{
		 get { } //Length: 5
	}

	public StatusEffect() { }

	public StatusEffectDefinition get_Definition() { }

	public virtual string GetName() { }

	public StatusEffectConfig ToProto() { }

}

