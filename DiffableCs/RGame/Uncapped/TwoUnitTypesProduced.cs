namespace Uncapped;

public class TwoUnitTypesProduced : Condition
{
	public IntKey<UnitType> UnitType1; //Field offset: 0x18
	private LabelFilter _filter1; //Field offset: 0x20
	public int RequiredCountNumber1; //Field offset: 0x28
	public AssetReference Highlight1; //Field offset: 0x30
	public IntKey<UnitType> UnitType2; //Field offset: 0x38
	private LabelFilter _filter2; //Field offset: 0x40
	public int RequiredCountNumber2; //Field offset: 0x48
	public AssetReference Highlight2; //Field offset: 0x50
	private StringVariable _producedCount1; //Field offset: 0x58
	private StringVariable _requireCount1; //Field offset: 0x60
	private StringVariable[] _hotKeyNames1; //Field offset: 0x68
	private StringVariable _hotKeyName1; //Field offset: 0x70
	private StringVariable _unitName1; //Field offset: 0x78
	private StringVariable _producedCount2; //Field offset: 0x80
	private StringVariable _requireCount2; //Field offset: 0x88
	private StringVariable[] _hotKeyNames2; //Field offset: 0x90
	private StringVariable _hotKeyName2; //Field offset: 0x98
	private StringVariable _unitName2; //Field offset: 0xA0
	private CommandPanel _commandPanel; //Field offset: 0xA8

	public TwoUnitTypesProduced() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

