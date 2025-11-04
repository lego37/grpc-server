namespace Uncapped;

public class CastAbilityCondition : Condition
{
	public AbilityGroup Ability; //Field offset: 0x18
	private CommandPanel _commandPanel; //Field offset: 0x20

	public CastAbilityCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private AbilityButtonAction FindButton(IGameDependenciesProvider dependenciesProvider) { }

}

