namespace Uncapped;

public class CameraMoveCondition : Condition
{
	public MapMarkerDef MapMarker; //Field offset: 0x18
	public float DistanceThreshold; //Field offset: 0x20
	public AssetReference Highlight; //Field offset: 0x28
	private StringVariable _hotKeyName; //Field offset: 0x30
	private ControlGroupPanel _controlGroupPanel; //Field offset: 0x38

	public CameraMoveCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

