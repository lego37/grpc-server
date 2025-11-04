namespace Uncapped;

public class FromAbilityCondition : Condition
{
	public IntKey<Ability> Ability; //Field offset: 0x18

	public FromAbilityCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

