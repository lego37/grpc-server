namespace Uncapped;

public class TechUpStartedCondition : Condition
{
	public AbilityButton UpgradeAbilityButton; //Field offset: 0x18
	public AbilityGroup UpgradeAbility; //Field offset: 0x20
	public bool ExecuteOnce; //Field offset: 0x28
	public AssetReference Highlight; //Field offset: 0x30
	private StringVariable _hotKeyName; //Field offset: 0x38
	private StringVariable _abilityName; //Field offset: 0x40
	private bool _executedOnce; //Field offset: 0x48
	private CommandPanel _commandPanel; //Field offset: 0x50

	public TechUpStartedCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private AbilityButtonAction FindButton(IGameDependenciesProvider dependenciesProvider) { }

}

