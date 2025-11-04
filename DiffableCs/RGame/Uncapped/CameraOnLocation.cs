namespace Uncapped;

public class CameraOnLocation : Condition
{
	public MapMarkerDef Marker; //Field offset: 0x18
	public float PercentageWithinView; //Field offset: 0x20

	public CameraOnLocation() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

