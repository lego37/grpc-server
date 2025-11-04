namespace Uncapped;

[CreateAssetMenu(fileName = "BuildUnitFromDeckAbilityGroup", menuName = "Scriptable Objects/Abilities/Ability Group/Build Unit From Deck Ability Group", order = -1)]
public class BuildUnitFromDeckAbilityGroup : AbilityGroup, ICreateUnitDeckAbility
{
	protected EntityConfig _entityConfig; //Field offset: 0x70
	[SerializeField]
	protected BuildUnitFromDeckAbilityDefinition _buildUnitFromDeckAbilityDefinition; //Field offset: 0x78

	public BuildUnitFromDeckAbilityDefinition BuildUnitFromDeckAbilityDefinition
	{
		 get { } //Length: 5
	}

	public virtual AbilityCastType CastType
	{
		 get { } //Length: 19
	}

	public override EntityConfig EntityConfig
	{
		 get { } //Length: 5
	}

	protected virtual bool ShowAbilityGroupType
	{
		 get { } //Length: 3
	}

	protected virtual bool ShowAbilityVisual
	{
		 get { } //Length: 3
	}

	protected virtual bool ShowCastType
	{
		 get { } //Length: 3
	}

	protected virtual bool ShowInGameTooltipTag
	{
		 get { } //Length: 3
	}

	protected virtual bool ShowName
	{
		 get { } //Length: 3
	}

	public BuildUnitFromDeckAbilityGroup() { }

	public BuildUnitFromDeckAbilityDefinition get_BuildUnitFromDeckAbilityDefinition() { }

	public virtual AbilityCastType get_CastType() { }

	public override EntityConfig get_EntityConfig() { }

	protected virtual bool get_ShowAbilityGroupType() { }

	protected virtual bool get_ShowAbilityVisual() { }

	protected virtual bool get_ShowCastType() { }

	protected virtual bool get_ShowInGameTooltipTag() { }

	protected virtual bool get_ShowName() { }

	public virtual IntKey<AbilityPresentationElement> GetAbilityVisual() { }

	public void SetEntityConfig(EntityConfig entityConfig) { }

}

