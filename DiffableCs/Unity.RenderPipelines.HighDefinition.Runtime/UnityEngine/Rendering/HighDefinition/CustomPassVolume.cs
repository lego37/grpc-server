namespace UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class CustomPassVolume : MonoBehaviour, IVolume
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<CustomPass> <>9__26_0; //Field offset: 0x8
		public static Comparison<CustomPassVolume> <>9__34_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <OnEnable>b__26_0(CustomPass c) { }

		internal int <Update>b__34_0(CustomPassVolume v1, CustomPassVolume v2) { }

	}

	private static HashSet<CustomPassVolume> m_ActivePassVolumes; //Field offset: 0x0
	private static List<CustomPassVolume> m_OverlappingPassVolumes; //Field offset: 0x8
	private static List<CustomPassInjectionPoint> m_InjectionPoints; //Field offset: 0x10
	[FormerlySerializedAs("isGlobal")]
	[SerializeField]
	private bool m_IsGlobal; //Field offset: 0x20
	[Min(0)]
	public float fadeRadius; //Field offset: 0x24
	[Tooltip("Sets the Volume priority in the stack. A higher value means higher priority. You can use negative values.")]
	public float priority; //Field offset: 0x28
	[SerializeReference]
	public List<CustomPass> customPasses; //Field offset: 0x30
	public CustomPassInjectionPoint injectionPoint; //Field offset: 0x38
	[SerializeField]
	internal Camera m_TargetCamera; //Field offset: 0x40
	[CompilerGenerated]
	private float <fadeValue>k__BackingField; //Field offset: 0x48
	[SerializeField]
	internal bool useTargetCamera; //Field offset: 0x4C
	internal List<Collider> m_Colliders; //Field offset: 0x50
	private List<Collider> m_OverlappingColliders; //Field offset: 0x58

	public override List<Collider> colliders
	{
		 get { } //Length: 5
	}

	public private float fadeValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	private static List<CustomPassInjectionPoint> injectionPoints
	{
		private get { } //Length: 721
	}

	public override bool isGlobal
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public Camera targetCamera
	{
		 get { } //Length: 14
		 set { } //Length: 300
	}

	private static CustomPassVolume() { }

	public CustomPassVolume() { }

	[CompilerGenerated]
	internal static float <Update>g__GetVolumeExtent|34_1(CustomPassVolume volume) { }

	public CustomPass AddPassOfType(Type passType) { }

	public CustomPass AddPassOfType() { }

	internal void AggregateCullingParameters(ref ScriptableCullingParameters cullingParameters, HDCamera hdCamera) { }

	internal static void Cleanup() { }

	internal void CleanupPasses() { }

	internal static Nullable<CullingResults> Cull(ScriptableRenderContext renderContext, HDCamera hdCamera) { }

	internal bool Execute(RenderGraph renderGraph, HDCamera hdCamera, CullingResults cullingResult, CullingResults cameraCullingResult, in RenderTargets targets) { }

	public override List<Collider> get_colliders() { }

	[CompilerGenerated]
	public float get_fadeValue() { }

	private static List<CustomPassInjectionPoint> get_injectionPoints() { }

	public override bool get_isGlobal() { }

	public Camera get_targetCamera() { }

	[Obsolete("In order to support multiple custom pass volume per injection points, please use GetActivePassVolumes.")]
	public static CustomPassVolume GetActivePassVolume(CustomPassInjectionPoint injectionPoint) { }

	public static void GetActivePassVolumes(CustomPassInjectionPoint injectionPoint, List<CustomPassVolume> volumes) { }

	private bool IsVisible(HDCamera hdCamera) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static void Register(CustomPassVolume volume) { }

	[CompilerGenerated]
	private void set_fadeValue(float value) { }

	public override void set_isGlobal(bool value) { }

	public void set_targetCamera(Camera value) { }

	private static void UnRegister(CustomPassVolume volume) { }

	internal static void Update(HDCamera camera) { }

	internal bool WillExecuteInjectionPoint(HDCamera hdCamera) { }

}

