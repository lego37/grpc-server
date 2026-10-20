namespace Uncapped;

public class TimedHighlightCondition : Condition
{
	public MapMarkerDef MapTarget; //Field offset: 0x18
	public float WaitTime; //Field offset: 0x20
	public bool ShowVisual; //Field offset: 0x24
	public AssetReference Highlighter; //Field offset: 0x28
	public ConfirmationColor PreviewColor; //Field offset: 0x30

	public TimedHighlightCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private Transform GetFocusTransform(EventContext context) { }

}

