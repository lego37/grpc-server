namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Flexible Layout")]
[HelpURL("https://www.flexalon.com/docs/flexibleLayout")]
public class FlexalonFlexibleLayout : LayoutBase
{
	internal enum GapOptions
	{
		Fixed = 0,
		SpaceBetween = 1,
	}

	private class Line
	{
		public Vector3 Size; //Field offset: 0x10
		public Vector3 Position; //Field offset: 0x1C
		public List<FlexalonNode> Children; //Field offset: 0x28
		public List<Vector3> ChildSizes; //Field offset: 0x30
		public List<Vector3> ChildPositions; //Field offset: 0x38

		public Line() { }

	}

	[SerializeField]
	private Direction _direction; //Field offset: 0x30
	[SerializeField]
	private bool _wrap; //Field offset: 0x34
	[SerializeField]
	private Direction _wrapDirection; //Field offset: 0x38
	[SerializeField]
	private Align _horizontalAlign; //Field offset: 0x3C
	[SerializeField]
	private Align _verticalAlign; //Field offset: 0x40
	[SerializeField]
	private Align _depthAlign; //Field offset: 0x44
	[SerializeField]
	private Align _horizontalInnerAlign; //Field offset: 0x48
	[SerializeField]
	private Align _verticalInnerAlign; //Field offset: 0x4C
	[SerializeField]
	private Align _depthInnerAlign; //Field offset: 0x50
	[SerializeField]
	private GapOptions _gapType; //Field offset: 0x54
	[SerializeField]
	private float _gap; //Field offset: 0x58
	[SerializeField]
	private GapOptions _wrapGapType; //Field offset: 0x5C
	[SerializeField]
	private float _wrapGap; //Field offset: 0x60
	private List<Line> _lines; //Field offset: 0x68
	private List<FlexItem> _flexItems; //Field offset: 0x70

	public Align DepthAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Align DepthInnerAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Direction Direction
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public float Gap
	{
		 get { } //Length: 6
		 set { } //Length: 103
	}

	public GapOptions GapType
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Align HorizontalAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Align HorizontalInnerAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Align VerticalAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Align VerticalInnerAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public bool Wrap
	{
		 get { } //Length: 5
		 set { } //Length: 94
	}

	public Direction WrapDirection
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public float WrapGap
	{
		 get { } //Length: 6
		 set { } //Length: 103
	}

	public GapOptions WrapGapType
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public FlexalonFlexibleLayout() { }

	public virtual void Arrange(FlexalonNode node, Vector3 layoutSize) { }

	private void CreateLines(FlexalonNode node, int flexAxis, int wrapAxis, int thirdAxis, bool wrap, Vector3 size, float maxLineSize, bool measure) { }

	private void FillFlexAxis(float size, int flexAxis) { }

	private void FillThirdAxis(float size, int thirdAxis) { }

	private void FillWrapAxis(float size, int wrapAxis) { }

	public Align get_DepthAlign() { }

	public Align get_DepthInnerAlign() { }

	public Direction get_Direction() { }

	public float get_Gap() { }

	public GapOptions get_GapType() { }

	public Align get_HorizontalAlign() { }

	public Align get_HorizontalInnerAlign() { }

	public Align get_VerticalAlign() { }

	public Align get_VerticalInnerAlign() { }

	public bool get_Wrap() { }

	public Direction get_WrapDirection() { }

	public float get_WrapGap() { }

	public GapOptions get_WrapGapType() { }

	public virtual Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	private Vector3 MeasureLayoutSize(FlexalonNode node, bool wrap, int flexAxis, int wrapAxis, int thirdAxis, Vector3 size, Vector3 min, Vector3 max) { }

	private Vector3 MeasureTotalLineSize(bool wrap, int flexAxis, int wrapAxis, int thirdAxis) { }

	public void set_DepthAlign(Align value) { }

	public void set_DepthInnerAlign(Align value) { }

	public void set_Direction(Direction value) { }

	public void set_Gap(float value) { }

	public void set_GapType(GapOptions value) { }

	public void set_HorizontalAlign(Align value) { }

	public void set_HorizontalInnerAlign(Align value) { }

	public void set_VerticalAlign(Align value) { }

	public void set_VerticalInnerAlign(Align value) { }

	public void set_Wrap(bool value) { }

	public void set_WrapDirection(Direction value) { }

	public void set_WrapGap(float value) { }

	public void set_WrapGapType(GapOptions value) { }

	private void SetChildSize(Line line, int index, int axis, float size, float layoutSize) { }

	private void UpdateFillSizes(Vector3 size, int flexAxis, int wrapAxis, int thirdAxis) { }

}

