namespace Uncapped;

public class SetRallyPointCondition : Condition
{
	public MapMarkerDef MapTarget; //Field offset: 0x18
	[SerializeReference]
	public CastAbilityOnMapTranformSearch Location; //Field offset: 0x20
	public float Radius; //Field offset: 0x28
	public bool ShowVisual; //Field offset: 0x2C
	public ConfirmationColor PreviewColor; //Field offset: 0x30
	public AssetReference HoverObject; //Field offset: 0x38
	public float HeightOffset; //Field offset: 0x40
	public bool RangePreviewStayIfComplete; //Field offset: 0x44
	public AssetReference AttackPreview; //Field offset: 0x48
	public AssetReference UIOnLocation; //Field offset: 0x50
	public LocalizedString AlternativeOnlocationText; //Field offset: 0x58

	public SetRallyPointCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private Transform GetFocusTransform(EventContext context) { }

	private static Nullable<Vector3> GetRallyPointPositionForFrame(EventContext context, Perspective mapPerspective, IReadOnlySimFrameComponentBuffers buffers) { }

}

