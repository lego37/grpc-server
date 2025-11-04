namespace Uncapped;

public class CoreButtonPressCondition : Condition
{
	public AbilityButton TargetCoreAbilityButton; //Field offset: 0x18
	public AssetReference Highlight; //Field offset: 0x20
	private StringVariable _hotKeyName; //Field offset: 0x28
	private CommandPanel _commandPanel; //Field offset: 0x30

	public CoreButtonPressCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

