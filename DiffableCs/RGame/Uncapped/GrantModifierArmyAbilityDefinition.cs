namespace Uncapped;

[CreateAssetMenu(fileName = "GrantModifierArmyAbilityDefinition", menuName = "Scriptable Objects/Abilities/GrantModifierArmyAbilityDefinition")]
public sealed class GrantModifierArmyAbilityDefinition : AbilityDefinition
{
	[SerializeField]
	private IntKey<Modifier> _modifier; //Field offset: 0x48
	[SerializeField]
	private LabelFilter _modifierTargetFilter; //Field offset: 0x50

	public LabelFilter ModifierTargetFilter
	{
		 get { } //Length: 5
	}

	public GrantModifierArmyAbilityDefinition() { }

	public LabelFilter get_ModifierTargetFilter() { }

	public virtual AbilityConfig ToProto() { }

}

