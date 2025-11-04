namespace Doozy.Runtime.UIDesigner.Utils;

public static class DesignerUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RectTransform, Single> <>9__6_0; //Field offset: 0x8
		public static Func<RectTransform, Single> <>9__6_2; //Field offset: 0x10
		public static Func<RectTransform, Single> <>9__6_3; //Field offset: 0x18
		public static Func<RectTransform, Single> <>9__6_6; //Field offset: 0x20
		public static Func<RectTransform, Single> <>9__6_8; //Field offset: 0x28
		public static Func<RectTransform, Single> <>9__7_0; //Field offset: 0x30
		public static Func<RectTransform, Single> <>9__7_2; //Field offset: 0x38
		public static Func<RectTransform, Single> <>9__7_3; //Field offset: 0x40
		public static Func<RectTransform, Single> <>9__7_6; //Field offset: 0x48
		public static Func<RectTransform, Single> <>9__7_8; //Field offset: 0x50
		public static Func<RectTransform, Single> <>9__13_0; //Field offset: 0x58
		public static Func<RectTransform, Single> <>9__13_1; //Field offset: 0x60
		public static Func<RectTransform, Single> <>9__20_0; //Field offset: 0x68
		public static Func<RectTransform, Single> <>9__20_1; //Field offset: 0x70

		private static <>c() { }

		public <>c() { }

		internal float <Distribute>b__13_0(RectTransform r) { }

		internal float <Distribute>b__13_1(RectTransform r) { }

		internal float <Distribute>b__20_0(RectTransform r) { }

		internal float <Distribute>b__20_1(RectTransform r) { }

		internal float <DistributeHorizontalWithSpacing>b__6_0(RectTransform r) { }

		internal float <DistributeHorizontalWithSpacing>b__6_2(RectTransform r) { }

		internal float <DistributeHorizontalWithSpacing>b__6_3(RectTransform r) { }

		internal float <DistributeHorizontalWithSpacing>b__6_6(RectTransform r) { }

		internal float <DistributeHorizontalWithSpacing>b__6_8(RectTransform r) { }

		internal float <DistributeVerticalWithSpacing>b__7_0(RectTransform r) { }

		internal float <DistributeVerticalWithSpacing>b__7_2(RectTransform r) { }

		internal float <DistributeVerticalWithSpacing>b__7_3(RectTransform r) { }

		internal float <DistributeVerticalWithSpacing>b__7_6(RectTransform r) { }

		internal float <DistributeVerticalWithSpacing>b__7_8(RectTransform r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public RectTransform keyObject; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal bool <AlignToKeyObject>b__0(RectTransform r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public RectTransform keyObject; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal bool <DistributeHorizontalWithSpacing>b__4(RectTransform r) { }

		internal bool <DistributeHorizontalWithSpacing>b__5(RectTransform r) { }

		internal bool <DistributeHorizontalWithSpacing>b__7(RectTransform r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_1
	{
		public Transform transformParent; //Field offset: 0x10

		public <>c__DisplayClass6_1() { }

		internal bool <DistributeHorizontalWithSpacing>b__1(RectTransform r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public RectTransform keyObject; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <DistributeVerticalWithSpacing>b__4(RectTransform r) { }

		internal bool <DistributeVerticalWithSpacing>b__5(RectTransform r) { }

		internal bool <DistributeVerticalWithSpacing>b__7(RectTransform r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_1
	{
		public Transform transformParent; //Field offset: 0x10

		public <>c__DisplayClass7_1() { }

		internal bool <DistributeVerticalWithSpacing>b__1(RectTransform r) { }

	}

	[IsReadOnly]
	private struct RotationInfo
	{
		[CompilerGenerated]
		private readonly RectTransform <rectTransform>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly Vector3 <worldRotation>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private readonly Vector3 <localRotation>k__BackingField; //Field offset: 0x14

		public Vector3 localRotation
		{
			[CompilerGenerated]
			 get { } //Length: 19
		}

		public RectTransform rectTransform
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public Vector3 worldRotation
		{
			[CompilerGenerated]
			 get { } //Length: 19
		}

		public RotationInfo(RectTransform rectTransform) { }

		[CompilerGenerated]
		public Vector3 get_localRotation() { }

		[CompilerGenerated]
		public RectTransform get_rectTransform() { }

		[CompilerGenerated]
		public Vector3 get_worldRotation() { }

		private Vector3 GetRotation(Space space) { }

		public void SetRotation(Space space, Axis axis, float value, bool relativeChange) { }

		public void SetRotation(Space space, float x, float y, float z, bool relativeChange) { }

		private void SetRotation(Space space, Vector3 value) { }

		public void SetRotationXY(Space space, float x, float y, bool relativeChange) { }

		public void SetRotationXZ(Space space, float x, float z, bool relativeChange) { }

		public void SetRotationYZ(Space space, float y, float z, bool relativeChange) { }

	}

	[IsReadOnly]
	private struct ScaleInfo
	{
		[CompilerGenerated]
		private readonly RectTransform <rectTransform>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly Vector3 <localScale>k__BackingField; //Field offset: 0x8

		public Vector3 localScale
		{
			[CompilerGenerated]
			 get { } //Length: 19
		}

		public RectTransform rectTransform
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public ScaleInfo(RectTransform rectTransform) { }

		[CompilerGenerated]
		public Vector3 get_localScale() { }

		[CompilerGenerated]
		public RectTransform get_rectTransform() { }

		private Vector3 GetScale() { }

		private void SetScale(Vector3 value) { }

		public void SetScaleX(float x, bool relativeChange) { }

		public void SetScaleXY(float x, float y, bool relativeChange) { }

		public void SetScaleY(float y, bool relativeChange) { }

	}

	[IsReadOnly]
	private struct SizeInfo
	{
		[CompilerGenerated]
		private readonly RectTransform <rectTransform>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly Vector2 <sizeDelta>k__BackingField; //Field offset: 0x8

		public RectTransform rectTransform
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public Vector2 sizeDelta
		{
			[CompilerGenerated]
			 get { } //Length: 19
		}

		public SizeInfo(RectTransform rectTransform) { }

		[CompilerGenerated]
		public RectTransform get_rectTransform() { }

		[CompilerGenerated]
		public Vector2 get_sizeDelta() { }

		private Vector2 GetSize() { }

		private void SetSize(Vector2 value) { }

		public void SetSizeX(float x, bool relativeChange) { }

		public void SetSizeXY(float x, float y, bool relativeChange) { }

		public void SetSizeY(float y, bool relativeChange) { }

	}

	private struct TargetInfo
	{
		[CompilerGenerated]
		private readonly RectTransform <rectTransform>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Transform <savedParent>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private int <savedSiblingIndex>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private Vector2 <savedPivot>k__BackingField; //Field offset: 0x14

		public RectTransform rectTransform
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
		}

		public private Transform savedParent
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private Vector2 savedPivot
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private int savedSiblingIndex
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 112
			[CompilerGenerated]
			private set { } //Length: 876
		}

		public TargetInfo(RectTransform rectTransform) { }

		[CompilerGenerated]
		[IsReadOnly]
		public RectTransform get_rectTransform() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Transform get_savedParent() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Vector2 get_savedPivot() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_savedSiblingIndex() { }

		public void Restore() { }

		[CompilerGenerated]
		private void set_savedParent(Transform value) { }

		[CompilerGenerated]
		private void set_savedPivot(Vector2 value) { }

		[CompilerGenerated]
		private void set_savedSiblingIndex(int value) { }

	}

	[CompilerGenerated]
	private static readonly List<RotationInfo> <currentRotationInfos>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly List<ScaleInfo> <currentScaleInfos>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly List<SizeInfo> <currentSizeInfos>k__BackingField; //Field offset: 0x10

	private static List<RotationInfo> currentRotationInfos
	{
		[CompilerGenerated]
		private get { } //Length: 83
	}

	private static List<ScaleInfo> currentScaleInfos
	{
		[CompilerGenerated]
		private get { } //Length: 84
	}

	private static List<SizeInfo> currentSizeInfos
	{
		[CompilerGenerated]
		private get { } //Length: 84
	}

	private static DesignerUtils() { }

	public static void Align(AlignTo alignTo, Align align, AlignMode alignMode, bool updateAnchors, RectTransform keyObject = null, RectTransform[] rectTransforms) { }

	private static void AlignRectTransform(Align align, AlignMode alignMode, bool updateAnchors, RectTransform rectTransform, float xMin, float xMax, float yMin, float yMax, float xCenter, float yCenter) { }

	public static void AlignToKeyObject(Align align, AlignMode alignMode, bool updateAnchors, RectTransform keyObject, RectTransform[] rectTransforms) { }

	public static void AlignToParent(Align align, AlignMode alignMode, bool updateAnchors, RectTransform[] rectTransforms) { }

	public static void AlignToRootCanvas(Align align, AlignMode alignMode, bool updateAnchors, RectTransform[] rectTransforms) { }

	public static void AlignToSelection(Align align, AlignMode alignMode, bool updateAnchors, RectTransform[] rectTransforms) { }

	public static void Distribute(AlignTo alignTo, Distribute distribute, RectTransform keyObject = null, float spacing = 0, RectTransform[] rectTransforms) { }

	private static void Distribute(Distribute distribute, float xMin, float xMax, float yMin, float yMax, RectTransform[] rectTransforms) { }

	private static void Distribute(Distribute distribute, float xMin, float xMax, float yMin, float yMax, float spacing, RectTransform[] rectTransforms) { }

	private static void DistributeHorizontalCenter(float spacing, float xMin, RectTransform[] rectTransforms) { }

	private static void DistributeHorizontalLeft(float spacing, float xMin, RectTransform[] rectTransforms) { }

	private static void DistributeHorizontalRight(float spacing, float xMax, RectTransform[] rectTransforms) { }

	public static void DistributeHorizontalWithSpacing(AlignTo alignTo, RectTransform keyObject, float spacing, RectTransform[] rectTransforms) { }

	public static void DistributeToKeyObject(Distribute distribute, RectTransform keyObject, float spacing, RectTransform[] rectTransforms) { }

	public static void DistributeToParent(Distribute distribute, RectTransform[] rectTransforms) { }

	public static void DistributeToRootCanvas(Distribute distribute, RectTransform[] rectTransforms) { }

	public static void DistributeToSelection(Distribute distribute, RectTransform[] rectTransforms) { }

	private static void DistributeVerticalBottom(float spacing, float yMin, RectTransform[] rectTransforms) { }

	private static void DistributeVerticalCenter(float spacing, float yMax, RectTransform[] rectTransforms) { }

	private static void DistributeVerticalTop(float spacing, float yMax, RectTransform[] rectTransforms) { }

	public static void DistributeVerticalWithSpacing(AlignTo alignTo, RectTransform keyObject, float spacing, RectTransform[] rectTransforms) { }

	[CompilerGenerated]
	private static List<RotationInfo> get_currentRotationInfos() { }

	[CompilerGenerated]
	private static List<ScaleInfo> get_currentScaleInfos() { }

	[CompilerGenerated]
	private static List<SizeInfo> get_currentSizeInfos() { }

	private static IEnumerable<RotationInfo> GetRotationInfos(RectTransform[] rectTransforms) { }

	private static IEnumerable<ScaleInfo> GetScaleInfos(RectTransform[] rectTransforms) { }

	private static IEnumerable<SizeInfo> GetSizeInfos(RectTransform[] rectTransforms) { }

	private static IEnumerable<TargetInfo> GetTargetInfos(RectTransform[] rectTransforms) { }

	public static void StartRotationChange(RectTransform[] rectTransforms) { }

	public static void StartScaleChange(RectTransform[] rectTransforms) { }

	public static void StartSizeChange(RectTransform[] rectTransforms) { }

	public static void StopRotationChange() { }

	public static void StopScaleChange() { }

	public static void StopSizeChange() { }

	public static void UpdateRotation(Space space, float x, float y, float z, bool relativeChange) { }

	public static void UpdateRotation(Space space, Axis axis, float value, bool relativeChange) { }

	public static void UpdateRotationXY(Space space, float x, float y, bool relativeChange) { }

	public static void UpdateRotationXZ(Space space, float x, float z, bool relativeChange) { }

	public static void UpdateRotationYZ(Space space, float y, float z, bool relativeChange) { }

	public static void UpdateScaleX(float x, bool relativeChange) { }

	public static void UpdateScaleXY(float x, float y, bool relativeChange) { }

	public static void UpdateScaleY(float y, bool relativeChange) { }

	public static void UpdateSizeX(float x, bool relativeChange) { }

	public static void UpdateSizeXY(float x, float y, bool relativeChange) { }

	public static void UpdateSizeY(float y, bool relativeChange) { }

}

