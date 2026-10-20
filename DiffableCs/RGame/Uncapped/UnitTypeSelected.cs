namespace Uncapped;

public class UnitTypeSelected : Condition
{
	public IntKey<UnitType> UnitType; //Field offset: 0x18
	public AssetReference Highlight; //Field offset: 0x20
	public LabelFilter Filter; //Field offset: 0x28
	private StringVariable _hotKeyName; //Field offset: 0x30
	private ControlGroupPanel _controlGroupPanel; //Field offset: 0x38

	public UnitTypeSelected() { }

	protected bool AnyUnitType() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

