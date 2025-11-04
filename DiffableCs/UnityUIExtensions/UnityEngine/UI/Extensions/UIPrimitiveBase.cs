namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof(CanvasRenderer))]
public class UIPrimitiveBase : MaskableGraphic, ILayoutElement, ICanvasRaycastFilter
{
	protected static Material s_ETC1DefaultUI; //Field offset: 0x0
	private List<Vector2> outputList; //Field offset: 0xE0
	[SerializeField]
	private Sprite m_Sprite; //Field offset: 0xE8
	private Sprite m_OverrideSprite; //Field offset: 0xF0
	internal float m_EventAlphaThreshold; //Field offset: 0xF8
	[SerializeField]
	private ResolutionMode m_improveResolution; //Field offset: 0xFC
	[SerializeField]
	protected float m_Resolution; //Field offset: 0x100
	[SerializeField]
	private bool m_useNativeSize; //Field offset: 0x104

	protected Sprite activeSprite
	{
		 get { } //Length: 230
	}

	public static Material defaultETC1GraphicMaterial
	{
		 get { } //Length: 398
	}

	public float eventAlphaThreshold
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public override float flexibleHeight
	{
		 get { } //Length: 9
	}

	public override float flexibleWidth
	{
		 get { } //Length: 9
	}

	public bool hasBorder
	{
		 get { } //Length: 397
	}

	public ResolutionMode ImproveResolution
	{
		 get { } //Length: 7
		 set { } //Length: 23
	}

	public override int layoutPriority
	{
		 get { } //Length: 3
	}

	public virtual Texture mainTexture
	{
		 get { } //Length: 779
	}

	public virtual Material material
	{
		 get { } //Length: 1057
		 set { } //Length: 8
	}

	public override float minHeight
	{
		 get { } //Length: 4
	}

	public override float minWidth
	{
		 get { } //Length: 4
	}

	public Sprite overrideSprite
	{
		 get { } //Length: 7
		 set { } //Length: 117
	}

	public float pixelsPerUnit
	{
		 get { } //Length: 586
	}

	public override float preferredHeight
	{
		 get { } //Length: 352
	}

	public override float preferredWidth
	{
		 get { } //Length: 352
	}

	public float Resolution
	{
		 get { } //Length: 9
		 set { } //Length: 25
	}

	public Sprite sprite
	{
		 get { } //Length: 8
		 set { } //Length: 117
	}

	public bool UseNativeSize
	{
		 get { } //Length: 8
		 set { } //Length: 23
	}

	protected UIPrimitiveBase() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	protected override void GeneratedUVs() { }

	protected Sprite get_activeSprite() { }

	public static Material get_defaultETC1GraphicMaterial() { }

	public float get_eventAlphaThreshold() { }

	public override float get_flexibleHeight() { }

	public override float get_flexibleWidth() { }

	public bool get_hasBorder() { }

	public ResolutionMode get_ImproveResolution() { }

	public override int get_layoutPriority() { }

	public virtual Texture get_mainTexture() { }

	public virtual Material get_material() { }

	public override float get_minHeight() { }

	public override float get_minWidth() { }

	public Sprite get_overrideSprite() { }

	public float get_pixelsPerUnit() { }

	public override float get_preferredHeight() { }

	public override float get_preferredWidth() { }

	public float get_Resolution() { }

	public Sprite get_sprite() { }

	public bool get_UseNativeSize() { }

	private Vector4 GetAdjustedBorders(Vector4 border, Rect rect) { }

	protected List<Vector2> IncreaseResolution(List<Vector2> input) { }

	protected Vector2[] IncreaseResolution(Vector2[] input) { }

	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) { }

	private Vector2 MapCoordinate(Vector2 local, Rect rect) { }

	protected virtual void OnEnable() { }

	protected override void ResolutionToNativeSize(float distance) { }

	public void set_eventAlphaThreshold(float value) { }

	public void set_ImproveResolution(ResolutionMode value) { }

	public virtual void set_material(Material value) { }

	public void set_overrideSprite(Sprite value) { }

	public void set_Resolution(float value) { }

	public void set_sprite(Sprite value) { }

	public void set_UseNativeSize(bool value) { }

	protected UIVertex[] SetVbo(Vector2[] vertices, Vector2[] uvs) { }

}

