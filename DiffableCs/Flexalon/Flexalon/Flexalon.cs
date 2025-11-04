namespace Flexalon;

[ExecuteAlways]
[HelpURL("https://www.flexalon.com/docs/coreConcepts")]
public class Flexalon : MonoBehaviour
{
	private class Node : FlexalonNode
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass140_0
		{
			public FlexalonModifier modifier; //Field offset: 0x10

			public <>c__DisplayClass140_0() { }

			internal bool <AddModifier>b__0(FlexalonModifier m) { }

		}

		public Node _parent; //Field offset: 0x10
		public int _index; //Field offset: 0x18
		public List<Node> _children; //Field offset: 0x20
		public bool _dirty; //Field offset: 0x28
		public bool _hasResult; //Field offset: 0x29
		public bool HasPositionUpdate; //Field offset: 0x2A
		public bool HasSizeUpdate; //Field offset: 0x2B
		public bool HasRotationUpdate; //Field offset: 0x2C
		public bool ReachedTargetPosition; //Field offset: 0x2D
		public bool ReachedTargetRotation; //Field offset: 0x2E
		public bool ReachedTargetScale; //Field offset: 0x2F
		public bool ReachedTargetRectSize; //Field offset: 0x30
		public bool UpdateDependents; //Field offset: 0x31
		public GameObject _gameObject; //Field offset: 0x38
		public Layout _method; //Field offset: 0x40
		public Constraint _constraint; //Field offset: 0x48
		private Adapter _adapter; //Field offset: 0x50
		public bool _customAdapter; //Field offset: 0x58
		public FlexalonResult _result; //Field offset: 0x60
		public FlexalonObject _flexalonObject; //Field offset: 0x68
		public Node _dependency; //Field offset: 0x70
		public List<Node> _dependents; //Field offset: 0x78
		public TransformUpdater _transformUpdater; //Field offset: 0x80
		public List<FlexalonModifier> _modifiers; //Field offset: 0x88
		[CompilerGenerated]
		private Action<FlexalonNode> ResultChanged; //Field offset: 0x90
		[CompilerGenerated]
		private bool <IsDragging>k__BackingField; //Field offset: 0x98
		private bool _hasFlexalonObject; //Field offset: 0x99
		public Boolean[] FillSizeChanged; //Field offset: 0xA0
		public Boolean[] ShrinkSizeChanged; //Field offset: 0xA8

		public override event Action<FlexalonNode> ResultChanged
		{
			[CompilerGenerated]
			 add { } //Length: 358
			[CompilerGenerated]
			 remove { } //Length: 358
		}

		public override Adapter Adapter
		{
			 get { } //Length: 255
		}

		public override IReadOnlyList<FlexalonNode> Children
		{
			 get { } //Length: 5
		}

		public override Constraint Constraint
		{
			 get { } //Length: 5
		}

		public FlexalonNode Dependency
		{
			 get { } //Length: 5
		}

		public override bool Dirty
		{
			 get { } //Length: 5
		}

		public override FlexalonObject FlexalonObject
		{
			 get { } //Length: 5
		}

		public override GameObject GameObject
		{
			 get { } //Length: 5
		}

		public bool HasDependents
		{
			 get { } //Length: 70
		}

		public override bool HasFlexalonObject
		{
			 get { } //Length: 8
		}

		public override bool HasResult
		{
			 get { } //Length: 5
		}

		public override int Index
		{
			 get { } //Length: 4
		}

		public override bool IsDragging
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 7
		}

		public override Directions Margin
		{
			 get { } //Length: 404
		}

		public override Layout Method
		{
			 get { } //Length: 5
			 set { } //Length: 82
		}

		public override IReadOnlyList<FlexalonModifier> Modifiers
		{
			 get { } //Length: 8
		}

		public override Vector3 Offset
		{
			 get { } //Length: 132
		}

		public override Directions Padding
		{
			 get { } //Length: 404
		}

		public override FlexalonNode Parent
		{
			 get { } //Length: 5
		}

		public override FlexalonResult Result
		{
			 get { } //Length: 5
		}

		public override Quaternion Rotation
		{
			 get { } //Length: 113
		}

		public override Vector3 Scale
		{
			 get { } //Length: 133
		}

		public override Vector3 Size
		{
			 get { } //Length: 147
		}

		public override Vector3 SizeOfParent
		{
			 get { } //Length: 147
		}

		private bool SkipInactive
		{
			private get { } //Length: 191
		}

		public override bool SkipLayout
		{
			 get { } //Length: 243
		}

		public Node() { }

		[CompilerGenerated]
		public override void add_ResultChanged(Action<FlexalonNode> value) { }

		public override void AddChild(FlexalonNode child) { }

		public override void AddModifier(FlexalonModifier modifier) { }

		public override void ApplyScaleAndRotation() { }

		public override bool CanShrink(int axis) { }

		public void CheckDefaultAdapter() { }

		public void ClearDependents() { }

		public override void Detach() { }

		public override void DetachAllChildren() { }

		public void DetectRectTransformChanged() { }

		public override void ForceUpdate() { }

		public override Adapter get_Adapter() { }

		public override IReadOnlyList<FlexalonNode> get_Children() { }

		public override Constraint get_Constraint() { }

		public FlexalonNode get_Dependency() { }

		public override bool get_Dirty() { }

		public override FlexalonObject get_FlexalonObject() { }

		public override GameObject get_GameObject() { }

		public bool get_HasDependents() { }

		public override bool get_HasFlexalonObject() { }

		public override bool get_HasResult() { }

		public override int get_Index() { }

		[CompilerGenerated]
		public override bool get_IsDragging() { }

		public override Directions get_Margin() { }

		public override Layout get_Method() { }

		public override IReadOnlyList<FlexalonModifier> get_Modifiers() { }

		public override Vector3 get_Offset() { }

		public override Directions get_Padding() { }

		public override FlexalonNode get_Parent() { }

		public override FlexalonResult get_Result() { }

		public override Quaternion get_Rotation() { }

		public override Vector3 get_Scale() { }

		public override Vector3 get_Size() { }

		public override Vector3 get_SizeOfParent() { }

		private bool get_SkipInactive() { }

		public override bool get_SkipLayout() { }

		public override Vector3 GetArrangeSize() { }

		public Quaternion GetBoxRotation() { }

		public Vector3 GetBoxScale() { }

		public override FlexalonNode GetChild(int index) { }

		public Vector3 GetMaxSize(Vector3 parentLayoutSize) { }

		public override float GetMaxSize(int axis, float parentLayoutSize) { }

		public float GetMaxSize(Axis axis, float fillSize) { }

		public Vector3 GetMaxSize(Vector3 parentLayoutSize, bool withMargin) { }

		public float GetMaxSize(Axis axis, float parentLayoutSize, bool withMargin) { }

		public MinMaxSizeType GetMaxSizeType(Axis axis) { }

		public MinMaxSizeType GetMaxSizeType(int axis) { }

		public override Vector3 GetMeasureSize(Vector3 layoutSize) { }

		public override float GetMeasureSize(int axis, float layoutSize) { }

		public float GetMinSize(Axis axis, float parentLayoutSize) { }

		public override Vector3 GetMinSize(Vector3 parentLayoutSize) { }

		public float GetMinSize(Axis axis, float parentLayoutSize, bool withMargin) { }

		public override float GetMinSize(int axis, float parentLayoutSize) { }

		public Vector3 GetMinSize(Vector3 parentLayoutSize, bool withMargin) { }

		public MinMaxSizeType GetMinSizeType(Axis axis) { }

		public MinMaxSizeType GetMinSizeType(int axis) { }

		private Vector3 GetRootFillSize() { }

		public override SizeType GetSizeType(int axis) { }

		public override SizeType GetSizeType(Axis axis) { }

		public override Vector3 GetWorldBoxPosition(Vector3 scale, bool includePadding) { }

		public override Vector3 GetWorldBoxScale(bool includeLocalScale) { }

		public override void InsertChild(FlexalonNode child, int index) { }

		public bool IsShrunk() { }

		public override void MarkDirty() { }

		private void MarkDirtyDown() { }

		public void NotifyResultChanged() { }

		public void RecordResultUndo() { }

		public void RefreshResult() { }

		[CompilerGenerated]
		public override void remove_ResultChanged(Action<FlexalonNode> value) { }

		public override void RemoveModifier(FlexalonModifier modifier) { }

		public void ResetFillShrinkChanged() { }

		public void ResetShrinkFillSize() { }

		[CompilerGenerated]
		public override void set_IsDragging(bool value) { }

		public void set_Method(Layout value) { }

		public override void SetAdapter(Adapter adapter) { }

		public void SetComponentScale(Vector3 scale) { }

		public override void SetConstraint(Constraint constraint, FlexalonNode target) { }

		public void SetDependency(FlexalonNode node) { }

		public void SetFillSize(Vector3 fillSize) { }

		public void SetFillSize(int axis, float size) { }

		public override void SetFlexalonObject(FlexalonObject obj) { }

		public override void SetMethod(Layout method) { }

		public override void SetPositionResult(Vector3 position) { }

		public void SetResultToCurrentTransform() { }

		public override void SetRotationResult(Quaternion quaternion) { }

		public override void SetShrinkFillSize(int axis, float childSize, float layoutSize, bool includesSizeOfParent) { }

		public override void SetShrinkFillSize(Vector3 childSize, Vector3 layoutSize, bool includesSizeOfParent) { }

		public void SetShrinkSize(int axis, float size) { }

		public override void SetTransformUpdater(TransformUpdater updater) { }

		public void UpdateRootFillSize() { }

	}

	private static Flexalon _instance; //Field offset: 0x0
	private static Vector3 _defaultSize; //Field offset: 0x8
	private static bool _undoRedo; //Field offset: 0x14
	private static bool _recordFrameChanges; //Field offset: 0x15
	[SerializeField]
	private bool _updateInEditMode; //Field offset: 0x20
	[SerializeField]
	private bool _updateInPlayMode; //Field offset: 0x21
	[SerializeField]
	private bool _skipInactiveObjects; //Field offset: 0x22
	[SerializeField]
	private GameObject _inputProvider; //Field offset: 0x28
	private InputProvider _input; //Field offset: 0x30
	private HashSet<Node> _nodes; //Field offset: 0x38
	private Dictionary<GameObject, Node> _gameObjects; //Field offset: 0x40
	private DefaultTransformUpdater _defaultTransformUpdater; //Field offset: 0x48
	private HashSet<Node> _roots; //Field offset: 0x50
	private List<GameObject> _destroyed; //Field offset: 0x58
	public Action PreUpdate; //Field offset: 0x60

	public InputProvider InputProvider
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public IReadOnlyCollection<FlexalonNode> Nodes
	{
		 get { } //Length: 5
	}

	public static bool RecordFrameChanges
	{
		 get { } //Length: 125
		 set { } //Length: 89
	}

	public bool SkipInactiveObjects
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool UpdateInEditMode
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool UpdateInPlayMode
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static Flexalon() { }

	public Flexalon() { }

	public static Component AddComponent(GameObject go, Type type) { }

	public static T AddComponent(GameObject go) { }

	private static bool AnyAxisIsFill(Node child) { }

	private static bool AnyFillOrShrinkSizeChanged(Node child) { }

	private static bool AnyFillSizeChanged(Node child) { }

	private static bool AnyShrinkSizeChanged(Node child) { }

	private void Arrange(Node node) { }

	private void Awake() { }

	private static bool AxisIsFill(Node child, int axis) { }

	private void Compute(Node node) { }

	private void ComputeDependents(Node node) { }

	private void ComputeRectSize(Node node) { }

	private void ComputeScale(Node node) { }

	private void ComputeTransforms(Node node) { }

	private void Constrain(Node node) { }

	private Node CreateNode() { }

	private void DestroyNode(GameObject go) { }

	private static bool FillSizeChanged(Node child, int axis) { }

	public void ForceUpdate() { }

	public static Flexalon Get() { }

	public InputProvider get_InputProvider() { }

	public IReadOnlyCollection<FlexalonNode> get_Nodes() { }

	public static bool get_RecordFrameChanges() { }

	public bool get_SkipInactiveObjects() { }

	public bool get_UpdateInEditMode() { }

	public bool get_UpdateInPlayMode() { }

	private static Vector3 GetChildAvailableSize(Node node) { }

	public static InputProvider GetInputProvider() { }

	public static FlexalonNode GetNode(GameObject go) { }

	public static Flexalon GetOrCreate() { }

	public static FlexalonNode GetOrCreateNode(GameObject go) { }

	internal static bool IsRootCanvas(GameObject go) { }

	private void LateUpdate() { }

	private void Measure(Node node, Vector3 min, Vector3 max, bool includeChildren = true) { }

	private void MeasureAdapterSize(Node node, Vector3 center, Vector3 size, Vector3 min, Vector3 max) { }

	private void MeasureChild(Node node, bool includeChildren = true) { }

	private void MeasureChild(Node node, Vector3 parentLayoutSize, bool includeChildren) { }

	private void MeasureLayout(Node node, Vector3 min, Vector3 max) { }

	private void MeasureRoot(Node node) { }

	private static Vector3 MeasureSize(Node node) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnUndoRedo() { }

	public void set_InputProvider(InputProvider value) { }

	public static void set_RecordFrameChanges(bool value) { }

	public void set_SkipInactiveObjects(bool value) { }

	public void set_UpdateInEditMode(bool value) { }

	public void set_UpdateInPlayMode(bool value) { }

	private static bool ShrinkSizeChanged(Node child, int axis) { }

	internal static bool TryGetOrCreate(out Flexalon instance) { }

	public void UpdateDirtyNodes() { }

	private void UpdateTransforms(Node node) { }

}

