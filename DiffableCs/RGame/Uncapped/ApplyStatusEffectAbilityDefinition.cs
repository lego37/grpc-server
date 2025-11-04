namespace Uncapped;

[CreateAssetMenu(fileName = "ApplyStatusEffectAbility", menuName = "Scriptable Objects/Abilities/Apply Status Effect")]
public sealed class ApplyStatusEffectAbilityDefinition : AbilityDefinition
{
	[SerializeField]
	private IntKey<StatusEffect>[] _statusEffects; //Field offset: 0x48
	[SerializeReference]
	private IUnitEventData _eventData; //Field offset: 0x50

	public IUnitEventData EventData
	{
		 get { } //Length: 5
	}

	public IntKey<StatusEffect>[] StatusEffects
	{
		 get { } //Length: 5
	}

	public ApplyStatusEffectAbilityDefinition() { }

	public IUnitEventData get_EventData() { }

	public IntKey<StatusEffect>[] get_StatusEffects() { }

	public virtual AbilityConfig ToProto() { }

}

