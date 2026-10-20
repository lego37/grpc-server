namespace Uncapped;

public class HighlightLocation : Condition
{
	public MapMarkerDef MapTarget; //Field offset: 0x18
	public float Radius; //Field offset: 0x20
	public ConfirmationColor PreviewColor; //Field offset: 0x24
	public AssetReference AttackPreview; //Field offset: 0x28

	public HighlightLocation() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

