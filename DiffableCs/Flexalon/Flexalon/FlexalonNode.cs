namespace Flexalon;

public interface FlexalonNode
{

	public event Action<FlexalonNode> ResultChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public Adapter Adapter
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<FlexalonNode> Children
	{
		 get { } //Length: 0
	}

	public Constraint Constraint
	{
		 get { } //Length: 0
	}

	public bool Dirty
	{
		 get { } //Length: 0
	}

	public FlexalonObject FlexalonObject
	{
		 get { } //Length: 0
	}

	public GameObject GameObject
	{
		 get { } //Length: 0
	}

	public bool HasFlexalonObject
	{
		 get { } //Length: 0
	}

	public bool HasResult
	{
		 get { } //Length: 0
	}

	public int Index
	{
		 get { } //Length: 0
	}

	public bool IsDragging
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Directions Margin
	{
		 get { } //Length: 0
	}

	public Layout Method
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<FlexalonModifier> Modifiers
	{
		 get { } //Length: 0
	}

	public Vector3 Offset
	{
		 get { } //Length: 0
	}

	public Directions Padding
	{
		 get { } //Length: 0
	}

	public FlexalonNode Parent
	{
		 get { } //Length: 0
	}

	public FlexalonResult Result
	{
		 get { } //Length: 0
	}

	public Quaternion Rotation
	{
		 get { } //Length: 0
	}

	public Vector3 Scale
	{
		 get { } //Length: 0
	}

	public Vector3 Size
	{
		 get { } //Length: 0
	}

	public Vector3 SizeOfParent
	{
		 get { } //Length: 0
	}

	public bool SkipLayout
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_ResultChanged(Action<FlexalonNode> value) { }

	public void AddChild(FlexalonNode child) { }

	public void AddModifier(FlexalonModifier modifier) { }

	public void ApplyScaleAndRotation() { }

	public bool CanShrink(int axis) { }

	public void Detach() { }

	public void DetachAllChildren() { }

	public void ForceUpdate() { }

	public Adapter get_Adapter() { }

	public IReadOnlyList<FlexalonNode> get_Children() { }

	public Constraint get_Constraint() { }

	public bool get_Dirty() { }

	public FlexalonObject get_FlexalonObject() { }

	public GameObject get_GameObject() { }

	public bool get_HasFlexalonObject() { }

	public bool get_HasResult() { }

	public int get_Index() { }

	public bool get_IsDragging() { }

	public Directions get_Margin() { }

	public Layout get_Method() { }

	public IReadOnlyList<FlexalonModifier> get_Modifiers() { }

	public Vector3 get_Offset() { }

	public Directions get_Padding() { }

	public FlexalonNode get_Parent() { }

	public FlexalonResult get_Result() { }

	public Quaternion get_Rotation() { }

	public Vector3 get_Scale() { }

	public Vector3 get_Size() { }

	public Vector3 get_SizeOfParent() { }

	public bool get_SkipLayout() { }

	public Vector3 GetArrangeSize() { }

	public FlexalonNode GetChild(int index) { }

	public float GetMaxSize(int axis, float parentSize) { }

	public Vector3 GetMeasureSize(Vector3 layoutSize) { }

	public float GetMeasureSize(int axis, float layoutSize) { }

	public Vector3 GetMinSize(Vector3 parentSize) { }

	public float GetMinSize(int axis, float parentSize) { }

	public SizeType GetSizeType(int axis) { }

	public SizeType GetSizeType(Axis axis) { }

	public Vector3 GetWorldBoxPosition(Vector3 scale, bool includePadding) { }

	public Vector3 GetWorldBoxScale(bool includeLocalScale) { }

	public void InsertChild(FlexalonNode child, int index) { }

	public void MarkDirty() { }

	[CompilerGenerated]
	public void remove_ResultChanged(Action<FlexalonNode> value) { }

	public void RemoveModifier(FlexalonModifier modifier) { }

	public void set_IsDragging(bool value) { }

	public void SetAdapter(Adapter adapter) { }

	public void SetConstraint(Constraint constraint, FlexalonNode target) { }

	public void SetFlexalonObject(FlexalonObject obj) { }

	public void SetMethod(Layout method) { }

	public void SetPositionResult(Vector3 position) { }

	public void SetRotationResult(Quaternion quaternion) { }

	public void SetShrinkFillSize(int axis, float childSize, float layoutSize, bool includesSizeOfParent = false) { }

	public void SetShrinkFillSize(Vector3 childSize, Vector3 layoutSize, bool includesSizeOfParent = false) { }

	public void SetTransformUpdater(TransformUpdater updater) { }

}

