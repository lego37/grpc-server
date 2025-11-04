namespace Uncapped;

public class ActivateAbilityCondition : Condition
{
	public AbilityButton AbilityButton; //Field offset: 0x18
	public AbilityGroup Ability; //Field offset: 0x20
	public AssetReference Highlight; //Field offset: 0x28
	private StringVariable _hotKeyName; //Field offset: 0x30
	private StringVariable _abilityName; //Field offset: 0x38
	private CommandPanel _commandPanel; //Field offset: 0x40

	public ActivateAbilityCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private AbilityButtonAction FindButton(IGameDependenciesProvider dependenciesProvider) { }

}

