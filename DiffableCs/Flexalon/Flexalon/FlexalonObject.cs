namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Object")]
[DisallowMultipleComponent]
[HelpURL("https://www.flexalon.com/docs/flexalonObject")]
public class FlexalonObject : FlexalonComponent
{
	[SerializeField]
	private SizeType _widthType; //Field offset: 0x30
	[SerializeField]
	private float _width; //Field offset: 0x34
	[SerializeField]
	private float _widthOfParent; //Field offset: 0x38
	[SerializeField]
	private SizeType _heightType; //Field offset: 0x3C
	[SerializeField]
	private float _height; //Field offset: 0x40
	[SerializeField]
	private float _heightOfParent; //Field offset: 0x44
	[SerializeField]
	private SizeType _depthType; //Field offset: 0x48
	[SerializeField]
	private float _depth; //Field offset: 0x4C
	[SerializeField]
	private float _depthOfParent; //Field offset: 0x50
	[SerializeField]
	private MinMaxSizeType _minWidthType; //Field offset: 0x54
	[SerializeField]
	private float _minWidth; //Field offset: 0x58
	[SerializeField]
	private float _minWidthOfParent; //Field offset: 0x5C
	[SerializeField]
	private MinMaxSizeType _minHeightType; //Field offset: 0x60
	[SerializeField]
	private float _minHeight; //Field offset: 0x64
	[SerializeField]
	private float _minHeightOfParent; //Field offset: 0x68
	[SerializeField]
	private MinMaxSizeType _minDepthType; //Field offset: 0x6C
	[SerializeField]
	private float _minDepth; //Field offset: 0x70
	[SerializeField]
	private float _minDepthOfParent; //Field offset: 0x74
	[SerializeField]
	private MinMaxSizeType _maxWidthType; //Field offset: 0x78
	[SerializeField]
	private float _maxWidth; //Field offset: 0x7C
	[SerializeField]
	private float _maxWidthOfParent; //Field offset: 0x80
	[SerializeField]
	private MinMaxSizeType _maxHeightType; //Field offset: 0x84
	[SerializeField]
	private float _maxHeight; //Field offset: 0x88
	[SerializeField]
	private float _maxHeightOfParent; //Field offset: 0x8C
	[SerializeField]
	private MinMaxSizeType _maxDepthType; //Field offset: 0x90
	[SerializeField]
	private float _maxDepth; //Field offset: 0x94
	[SerializeField]
	private float _maxDepthOfParent; //Field offset: 0x98
	[SerializeField]
	private Vector3 _offset; //Field offset: 0x9C
	[SerializeField]
	private Vector3 _scale; //Field offset: 0xA8
	[SerializeField]
	private Quaternion _rotation; //Field offset: 0xB4
	[SerializeField]
	private float _marginLeft; //Field offset: 0xC4
	[SerializeField]
	private float _marginRight; //Field offset: 0xC8
	[SerializeField]
	private float _marginTop; //Field offset: 0xCC
	[SerializeField]
	private float _marginBottom; //Field offset: 0xD0
	[SerializeField]
	private float _marginFront; //Field offset: 0xD4
	[SerializeField]
	private float _marginBack; //Field offset: 0xD8
	[SerializeField]
	private float _paddingLeft; //Field offset: 0xDC
	[SerializeField]
	private float _paddingRight; //Field offset: 0xE0
	[SerializeField]
	private float _paddingTop; //Field offset: 0xE4
	[SerializeField]
	private float _paddingBottom; //Field offset: 0xE8
	[SerializeField]
	private float _paddingFront; //Field offset: 0xEC
	[SerializeField]
	private float _paddingBack; //Field offset: 0xF0
	[SerializeField]
	private bool _skipLayout; //Field offset: 0xF4

	public float Depth
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public float DepthOfParent
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public SizeType DepthType
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public float Height
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public float HeightOfParent
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public SizeType HeightType
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public Directions Margin
	{
		 get { } //Length: 297
		 set { } //Length: 196
	}

	public float MarginBack
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float MarginBottom
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float MarginFront
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float MarginLeft
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float MarginRight
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float MarginTop
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float MaxDepth
	{
		 get { } //Length: 9
		 set { } //Length: 34
	}

	public float MaxDepthOfParent
	{
		 get { } //Length: 9
		 set { } //Length: 34
	}

	public MinMaxSizeType MaxDepthType
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public float MaxHeight
	{
		 get { } //Length: 9
		 set { } //Length: 34
	}

	public float MaxHeightOfParent
	{
		 get { } //Length: 9
		 set { } //Length: 34
	}

	public MinMaxSizeType MaxHeightType
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public Vector3 MaxSize
	{
		 get { } //Length: 27
		 set { } //Length: 140
	}

	public Vector3 MaxSizeOfParent
	{
		 get { } //Length: 30
		 set { } //Length: 143
	}

	public float MaxWidth
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public float MaxWidthOfParent
	{
		 get { } //Length: 9
		 set { } //Length: 31
	}

	public MinMaxSizeType MaxWidthType
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public float MinDepth
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public float MinDepthOfParent
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public MinMaxSizeType MinDepthType
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public float MinHeight
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public float MinHeightOfParent
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public MinMaxSizeType MinHeightType
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public Vector3 MinSize
	{
		 get { } //Length: 21
		 set { } //Length: 128
	}

	public Vector3 MinSizeOfParent
	{
		 get { } //Length: 21
		 set { } //Length: 128
	}

	public float MinWidth
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public float MinWidthOfParent
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public MinMaxSizeType MinWidthType
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public Vector3 Offset
	{
		 get { } //Length: 25
		 set { } //Length: 28
	}

	public Directions Padding
	{
		 get { } //Length: 297
		 set { } //Length: 196
	}

	public float PaddingBack
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float PaddingBottom
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float PaddingFront
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float PaddingLeft
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float PaddingRight
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public float PaddingTop
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public Quaternion Rotation
	{
		 get { } //Length: 14
		 set { } //Length: 17
	}

	public Vector3 Scale
	{
		 get { } //Length: 25
		 set { } //Length: 28
	}

	public Vector3 Size
	{
		 get { } //Length: 21
		 set { } //Length: 128
	}

	public Vector3 SizeOfParent
	{
		 get { } //Length: 21
		 set { } //Length: 128
	}

	public bool SkipLayout
	{
		 get { } //Length: 8
		 set { } //Length: 13
	}

	public float Width
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public float WidthOfParent
	{
		 get { } //Length: 6
		 set { } //Length: 28
	}

	public SizeType WidthType
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public FlexalonObject() { }

	public float get_Depth() { }

	public float get_DepthOfParent() { }

	public SizeType get_DepthType() { }

	public float get_Height() { }

	public float get_HeightOfParent() { }

	public SizeType get_HeightType() { }

	public Directions get_Margin() { }

	public float get_MarginBack() { }

	public float get_MarginBottom() { }

	public float get_MarginFront() { }

	public float get_MarginLeft() { }

	public float get_MarginRight() { }

	public float get_MarginTop() { }

	public float get_MaxDepth() { }

	public float get_MaxDepthOfParent() { }

	public MinMaxSizeType get_MaxDepthType() { }

	public float get_MaxHeight() { }

	public float get_MaxHeightOfParent() { }

	public MinMaxSizeType get_MaxHeightType() { }

	public Vector3 get_MaxSize() { }

	public Vector3 get_MaxSizeOfParent() { }

	public float get_MaxWidth() { }

	public float get_MaxWidthOfParent() { }

	public MinMaxSizeType get_MaxWidthType() { }

	public float get_MinDepth() { }

	public float get_MinDepthOfParent() { }

	public MinMaxSizeType get_MinDepthType() { }

	public float get_MinHeight() { }

	public float get_MinHeightOfParent() { }

	public MinMaxSizeType get_MinHeightType() { }

	public Vector3 get_MinSize() { }

	public Vector3 get_MinSizeOfParent() { }

	public float get_MinWidth() { }

	public float get_MinWidthOfParent() { }

	public MinMaxSizeType get_MinWidthType() { }

	public Vector3 get_Offset() { }

	public Directions get_Padding() { }

	public float get_PaddingBack() { }

	public float get_PaddingBottom() { }

	public float get_PaddingFront() { }

	public float get_PaddingLeft() { }

	public float get_PaddingRight() { }

	public float get_PaddingTop() { }

	public Quaternion get_Rotation() { }

	public Vector3 get_Scale() { }

	public Vector3 get_Size() { }

	public Vector3 get_SizeOfParent() { }

	public bool get_SkipLayout() { }

	public float get_Width() { }

	public float get_WidthOfParent() { }

	public SizeType get_WidthType() { }

	protected virtual void Initialize() { }

	protected virtual void ResetProperties() { }

	public void set_Depth(float value) { }

	public void set_DepthOfParent(float value) { }

	public void set_DepthType(SizeType value) { }

	public void set_Height(float value) { }

	public void set_HeightOfParent(float value) { }

	public void set_HeightType(SizeType value) { }

	public void set_Margin(Directions value) { }

	public void set_MarginBack(float value) { }

	public void set_MarginBottom(float value) { }

	public void set_MarginFront(float value) { }

	public void set_MarginLeft(float value) { }

	public void set_MarginRight(float value) { }

	public void set_MarginTop(float value) { }

	public void set_MaxDepth(float value) { }

	public void set_MaxDepthOfParent(float value) { }

	public void set_MaxDepthType(MinMaxSizeType value) { }

	public void set_MaxHeight(float value) { }

	public void set_MaxHeightOfParent(float value) { }

	public void set_MaxHeightType(MinMaxSizeType value) { }

	public void set_MaxSize(Vector3 value) { }

	public void set_MaxSizeOfParent(Vector3 value) { }

	public void set_MaxWidth(float value) { }

	public void set_MaxWidthOfParent(float value) { }

	public void set_MaxWidthType(MinMaxSizeType value) { }

	public void set_MinDepth(float value) { }

	public void set_MinDepthOfParent(float value) { }

	public void set_MinDepthType(MinMaxSizeType value) { }

	public void set_MinHeight(float value) { }

	public void set_MinHeightOfParent(float value) { }

	public void set_MinHeightType(MinMaxSizeType value) { }

	public void set_MinSize(Vector3 value) { }

	public void set_MinSizeOfParent(Vector3 value) { }

	public void set_MinWidth(float value) { }

	public void set_MinWidthOfParent(float value) { }

	public void set_MinWidthType(MinMaxSizeType value) { }

	public void set_Offset(Vector3 value) { }

	public void set_Padding(Directions value) { }

	public void set_PaddingBack(float value) { }

	public void set_PaddingBottom(float value) { }

	public void set_PaddingFront(float value) { }

	public void set_PaddingLeft(float value) { }

	public void set_PaddingRight(float value) { }

	public void set_PaddingTop(float value) { }

	public void set_Rotation(Quaternion value) { }

	public void set_Scale(Vector3 value) { }

	public void set_Size(Vector3 value) { }

	public void set_SizeOfParent(Vector3 value) { }

	public void set_SkipLayout(bool value) { }

	public void set_Width(float value) { }

	public void set_WidthOfParent(float value) { }

	public void set_WidthType(SizeType value) { }

	protected virtual void UpdateProperties() { }

	protected virtual void Upgrade(int fromVersion) { }

}

