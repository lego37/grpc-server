namespace Uncapped;

public class TechUpCondition : Condition
{
	public uint ArmyId; //Field offset: 0x18
	public AbilityButton UpgradeAbilityButton; //Field offset: 0x1C
	public AbilityGroup UpgradeAbility; //Field offset: 0x20
	public bool MustBeComplete; //Field offset: 0x28
	public bool ShowHighlight; //Field offset: 0x29
	public AssetReference Highlight; //Field offset: 0x30
	private StringVariable _hotKeyName; //Field offset: 0x38
	private StringVariable _abilityName; //Field offset: 0x40
	private CommandPanel _commandPanel; //Field offset: 0x48

	public TechUpCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private AbilityButtonAction FindButton(IGameDependenciesProvider dependenciesProvider) { }

}

