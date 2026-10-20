namespace UnityEngine;

[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
public sealed class ReflectionProbe : Behaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass95_0
	{
		public Action<Cubemap> value; //Field offset: 0x10

		public <>c__DisplayClass95_0() { }

		internal void <add_defaultReflectionSet>b__0(Texture b) { }

		internal bool <add_defaultReflectionSet>b__1(Action<Texture> h) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass98_0
	{
		public Action<Texture> value; //Field offset: 0x10

		public <>c__DisplayClass98_0() { }

		internal bool <add_defaultReflectionTexture>b__0(Action<Texture> h) { }

	}

	internal enum ReflectionProbeEvent
	{
		ReflectionProbeAdded = 0,
		ReflectionProbeRemoved = 1,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged; //Field offset: 0x0
	private static Dictionary<Int32, Action`1<Texture>> registeredDefaultReflectionSetActions; //Field offset: 0x8
	private static List<Action`1<Texture>> registeredDefaultReflectionTextureActions; //Field offset: 0x10

	[Obsolete("ReflectionProbe.defaultReflectionSet has been deprecated. Use ReflectionProbe.defaultReflectionTexture. (UnityUpgradable) -> UnityEngine.ReflectionProbe.defaultReflectionTexture", False)]
	public static event Action<Cubemap> defaultReflectionSet
	{
		 add { } //Length: 595
		 remove { } //Length: 474
	}

	public static event Action<Texture> defaultReflectionTexture
	{
		 add { } //Length: 680
		 remove { } //Length: 131
	}

	public static event Action<ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 439
		[CompilerGenerated]
		 remove { } //Length: 439
	}

	public Color backgroundColor
	{
		 get { } //Length: 102
		 set { } //Length: 93
	}

	public Texture bakedTexture
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public float blendDistance
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	[NativeName("GlobalAABB")]
	public Bounds bounds
	{
		 get { } //Length: 108
	}

	public bool boxProjection
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	[NativeName("BoxOffset")]
	public Vector3 center
	{
		 get { } //Length: 104
		 set { } //Length: 93
	}

	public ReflectionProbeClearFlags clearFlags
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public int cullingMask
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public Texture customBakedTexture
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static Texture defaultTexture
	{
		 get { } //Length: 69
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static Vector4 defaultTextureHDRDecodeValues
	{
		 get { } //Length: 141
	}

	[NativeName("Far")]
	public float farClipPlane
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	[NativeName("HDR")]
	public bool hdr
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public int importance
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	[NativeName("IntensityMultiplier")]
	public float intensity
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static int maxBakedCubemapResolution
	{
		 get { } //Length: 69
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static int minBakedCubemapResolution
	{
		 get { } //Length: 69
	}

	public ReflectionProbeMode mode
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	[NativeName("Near")]
	public float nearClipPlane
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public RenderTexture realtimeTexture
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public ReflectionProbeRefreshMode refreshMode
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	[NativeName("RenderDynamicObjects")]
	public bool renderDynamicObjects
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public int resolution
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public float shadowDistance
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	[NativeName("BoxSize")]
	public Vector3 size
	{
		 get { } //Length: 104
		 set { } //Length: 93
	}

	public Texture texture
	{
		 get { } //Length: 78
	}

	public Vector4 textureHDRDecodeValues
	{
		[NativeName("CalculateHDRDecodeValues")]
		 get { } //Length: 102
	}

	public ReflectionProbeTimeSlicingMode timeSlicingMode
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NativeName("ProbeType")]
	[Obsolete("type property has been deprecated. Starting with Unity 5.4, the only supported reflection probe type is Cube.", True)]
	public ReflectionProbeType type
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	private static ReflectionProbe() { }

	public ReflectionProbe() { }

	public static void add_defaultReflectionSet(Action<Cubemap> value) { }

	public static void add_defaultReflectionTexture(Action<Texture> value) { }

	[CompilerGenerated]
	public static void add_reflectionProbeChanged(Action<ReflectionProbe, ReflectionProbeEvent> value) { }

	[FreeFunction("CubemapGPUBlend")]
	[NativeHeader("Runtime/Camera/CubemapGPUUtility.h")]
	public static bool BlendCubemap(Texture src, Texture dst, float blend, RenderTexture target) { }

	[RequiredByNativeCode]
	private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbeEvent probeEvent) { }

	[RequiredByNativeCode]
	private static void CallSetDefaultReflection(Texture defaultReflectionCubemap) { }

	public Color get_backgroundColor() { }

	private void get_backgroundColor_Injected(out Color ret) { }

	public Texture get_bakedTexture() { }

	public float get_blendDistance() { }

	public Bounds get_bounds() { }

	private void get_bounds_Injected(out Bounds ret) { }

	public bool get_boxProjection() { }

	public Vector3 get_center() { }

	private void get_center_Injected(out Vector3 ret) { }

	public ReflectionProbeClearFlags get_clearFlags() { }

	public int get_cullingMask() { }

	public Texture get_customBakedTexture() { }

	public static Texture get_defaultTexture() { }

	public static Vector4 get_defaultTextureHDRDecodeValues() { }

	private static void get_defaultTextureHDRDecodeValues_Injected(out Vector4 ret) { }

	public float get_farClipPlane() { }

	public bool get_hdr() { }

	public int get_importance() { }

	public float get_intensity() { }

	public static int get_maxBakedCubemapResolution() { }

	public static int get_minBakedCubemapResolution() { }

	public ReflectionProbeMode get_mode() { }

	public float get_nearClipPlane() { }

	public RenderTexture get_realtimeTexture() { }

	public ReflectionProbeRefreshMode get_refreshMode() { }

	public bool get_renderDynamicObjects() { }

	public int get_resolution() { }

	public float get_shadowDistance() { }

	public Vector3 get_size() { }

	private void get_size_Injected(out Vector3 ret) { }

	public Texture get_texture() { }

	[NativeName("CalculateHDRDecodeValues")]
	public Vector4 get_textureHDRDecodeValues() { }

	private void get_textureHDRDecodeValues_Injected(out Vector4 ret) { }

	public ReflectionProbeTimeSlicingMode get_timeSlicingMode() { }

	public ReflectionProbeType get_type() { }

	public bool IsFinishedRendering(int renderId) { }

	public static void remove_defaultReflectionSet(Action<Cubemap> value) { }

	public static void remove_defaultReflectionTexture(Action<Texture> value) { }

	[CompilerGenerated]
	public static void remove_reflectionProbeChanged(Action<ReflectionProbe, ReflectionProbeEvent> value) { }

	public int RenderProbe() { }

	public int RenderProbe(RenderTexture targetTexture) { }

	public void Reset() { }

	private int ScheduleRender(ReflectionProbeTimeSlicingMode timeSlicingMode, RenderTexture targetTexture) { }

	public void set_backgroundColor(Color value) { }

	private void set_backgroundColor_Injected(ref Color value) { }

	public void set_bakedTexture(Texture value) { }

	public void set_blendDistance(float value) { }

	public void set_boxProjection(bool value) { }

	public void set_center(Vector3 value) { }

	private void set_center_Injected(ref Vector3 value) { }

	public void set_clearFlags(ReflectionProbeClearFlags value) { }

	public void set_cullingMask(int value) { }

	public void set_customBakedTexture(Texture value) { }

	public void set_farClipPlane(float value) { }

	public void set_hdr(bool value) { }

	public void set_importance(int value) { }

	public void set_intensity(float value) { }

	public void set_mode(ReflectionProbeMode value) { }

	public void set_nearClipPlane(float value) { }

	public void set_realtimeTexture(RenderTexture value) { }

	public void set_refreshMode(ReflectionProbeRefreshMode value) { }

	public void set_renderDynamicObjects(bool value) { }

	public void set_resolution(int value) { }

	public void set_shadowDistance(float value) { }

	public void set_size(Vector3 value) { }

	private void set_size_Injected(ref Vector3 value) { }

	public void set_timeSlicingMode(ReflectionProbeTimeSlicingMode value) { }

	public void set_type(ReflectionProbeType value) { }

	[NativeMethod("UpdateSampleData")]
	[StaticAccessor("GetReflectionProbes()")]
	public static void UpdateCachedState() { }

}

