namespace Uncapped;

public class UnitTypeKilled : Condition
{
	public IntKey<UnitType> UnitType; //Field offset: 0x18
	public LabelFilter Filter; //Field offset: 0x20
	public int RequiredCount; //Field offset: 0x28
	public bool HighlightMapLocation; //Field offset: 0x2C
	public MapMarkerDef MapLocation; //Field offset: 0x30
	public AssetReference Highlighter; //Field offset: 0x38
	public float Radius; //Field offset: 0x40
	public ConfirmationColor PreviewColor; //Field offset: 0x44
	private StringVariable _killedCount; //Field offset: 0x48
	private StringVariable _requireCount; //Field offset: 0x50

	public UnitTypeKilled() { }

	protected bool AnyUnitType() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

