namespace UnityEngine.Splines;

[AddComponentMenu("Splines/Spline Container")]
[DefaultMember("Item")]
[ExecuteAlways]
public sealed class SplineContainer : MonoBehaviour, ISplineContainer, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public IReadOnlyList<Spline> value; //Field offset: 0x10
		public int i; //Field offset: 0x18
		public Predicate<Spline> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass21_0() { }

		internal bool <set_Splines>b__0(Spline spline) { }

	}

	private const string k_IconPath = "Packages/com.unity.splines/Editor/Resources/Icons/SplineComponent.png"; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<SplineContainer, Int32> SplineAdded; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<SplineContainer, Int32> SplineRemoved; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<SplineContainer, Int32, Int32> SplineReordered; //Field offset: 0x10
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	private Spline m_Spline; //Field offset: 0x20
	[SerializeField]
	private Spline[] m_Splines; //Field offset: 0x28
	[SerializeField]
	private KnotLinkCollection m_Knots; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"previousIndex", "newIndex"}])]
	private List<ValueTuple`2<Int32, Int32>> m_ReorderedSplinesIndices; //Field offset: 0x38
	private List<Int32> m_RemovedSplinesIndices; //Field offset: 0x40
	private List<Int32> m_AddedSplinesIndices; //Field offset: 0x48
	private ReadOnlyCollection<Spline> m_ReadOnlySplines; //Field offset: 0x50
	private Dictionary<ISpline, NativeSpline> m_NativeSplinesCache; //Field offset: 0x58
	private float4x4 m_NativeSplinesCacheTransform; //Field offset: 0x60

	public static event Action<SplineContainer, Int32> SplineAdded
	{
		[CompilerGenerated]
		 add { } //Length: 391
		[CompilerGenerated]
		 remove { } //Length: 391
	}

	public static event Action<SplineContainer, Int32> SplineRemoved
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<SplineContainer, Int32, Int32> SplineReordered
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	private bool IsNonUniformlyScaled
	{
		private get { } //Length: 233
	}

	public Spline Item
	{
		 get { } //Length: 43
	}

	public override KnotLinkCollection KnotLinkCollection
	{
		 get { } //Length: 5
	}

	public Spline Spline
	{
		 get { } //Length: 53
		 set { } //Length: 99
	}

	public override IReadOnlyList<Spline> Splines
	{
		 get { } //Length: 305
		 set { } //Length: 4070
	}

	public SplineContainer() { }

	[CompilerGenerated]
	public static void add_SplineAdded(Action<SplineContainer, Int32> value) { }

	[CompilerGenerated]
	public static void add_SplineRemoved(Action<SplineContainer, Int32> value) { }

	[CompilerGenerated]
	public static void add_SplineReordered(Action<SplineContainer, Int32, Int32> value) { }

	public float CalculateLength(int splineIndex) { }

	public float CalculateLength() { }

	internal void ClearCaches() { }

	private void DisposeNativeSplinesCache() { }

	public bool Evaluate(T spline, float t, out float3 position, out float3 tangent, out float3 upVector) { }

	public bool Evaluate(int splineIndex, float t, out float3 position, out float3 tangent, out float3 upVector) { }

	public bool Evaluate(float t, out float3 position, out float3 tangent, out float3 upVector) { }

	public float3 EvaluateAcceleration(int splineIndex, float t) { }

	public float3 EvaluateAcceleration(float t) { }

	public float3 EvaluateAcceleration(T spline, float t) { }

	public float3 EvaluatePosition(T spline, float t) { }

	public float3 EvaluatePosition(float t) { }

	public float3 EvaluatePosition(int splineIndex, float t) { }

	public float3 EvaluateTangent(float t) { }

	public float3 EvaluateTangent(int splineIndex, float t) { }

	public float3 EvaluateTangent(T spline, float t) { }

	public float3 EvaluateUpVector(T spline, float t) { }

	public float3 EvaluateUpVector(int splineIndex, float t) { }

	public float3 EvaluateUpVector(float t) { }

	private bool get_IsNonUniformlyScaled() { }

	public Spline get_Item(int index) { }

	public override KnotLinkCollection get_KnotLinkCollection() { }

	public Spline get_Spline() { }

	public override IReadOnlyList<Spline> get_Splines() { }

	private NativeSpline GetOrBakeNativeSpline(T spline) { }

	private static int IndexOf(IReadOnlyList<Spline> self, Spline elementToFind) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKnotModified(Spline spline, int index) { }

	private void OnSplineChanged(Spline spline, int index, SplineModification modificationType) { }

	[CompilerGenerated]
	public static void remove_SplineAdded(Action<SplineContainer, Int32> value) { }

	[CompilerGenerated]
	public static void remove_SplineRemoved(Action<SplineContainer, Int32> value) { }

	[CompilerGenerated]
	public static void remove_SplineReordered(Action<SplineContainer, Int32, Int32> value) { }

	public void set_Spline(Spline value) { }

	public override void set_Splines(IReadOnlyList<Spline> value) { }

	public void Warmup() { }

}

