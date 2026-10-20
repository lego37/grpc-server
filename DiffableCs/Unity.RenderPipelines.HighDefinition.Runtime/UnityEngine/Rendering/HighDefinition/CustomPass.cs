namespace UnityEngine.Rendering.HighDefinition;

public abstract class CustomPass : IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<ExecutePassData> <>9__36_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <ExecuteInternal>b__36_0(ExecutePassData data, RenderGraphContext ctx) { }

	}

	[CompilerGenerated]
	private sealed class <RegisterMaterialForInspector>d__55 : IEnumerable<Material>, IEnumerable, IEnumerator<Material>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Material <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

		private override Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <RegisterMaterialForInspector>d__55(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Material> System.Collections.Generic.IEnumerable<UnityEngine.Material>.GetEnumerator() { }

		[DebuggerHidden]
		private override Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class ExecutePassData
	{
		public CustomPass customPass; //Field offset: 0x10
		public CullingResults cullingResult; //Field offset: 0x18
		public CullingResults cameraCullingResult; //Field offset: 0x28
		public HDCamera hdCamera; //Field offset: 0x38

		public ExecutePassData() { }

	}

	internal enum RenderQueueType
	{
		OpaqueNoAlphaTest = 0,
		OpaqueAlphaTest = 1,
		AllOpaque = 2,
		AfterPostProcessOpaque = 3,
		PreRefraction = 4,
		Transparent = 5,
		LowTransparent = 6,
		AllTransparent = 7,
		AllTransparentWithLowRes = 8,
		AfterPostProcessTransparent = 9,
		Overlay = 11,
		All = 10,
	}

	public struct RenderTargets
	{
		public Lazy<RTHandle> customColorBuffer; //Field offset: 0x0
		public Lazy<RTHandle> customDepthBuffer; //Field offset: 0x8
		public TextureHandle colorBufferRG; //Field offset: 0x10
		public TextureHandle nonMSAAColorBufferRG; //Field offset: 0x18
		public TextureHandle depthBufferRG; //Field offset: 0x20
		public TextureHandle normalBufferRG; //Field offset: 0x28
		public TextureHandle motionVectorBufferRG; //Field offset: 0x30

	}

	internal enum TargetBuffer
	{
		Camera = 0,
		Custom = 1,
		None = 2,
	}

	private enum Version
	{
		Initial = 0,
	}

	[FormerlySerializedAs("name")]
	[SerializeField]
	private string m_Name; //Field offset: 0x10
	private ProfilingSampler m_ProfilingSampler; //Field offset: 0x18
	public bool enabled; //Field offset: 0x20
	public TargetBuffer targetColorBuffer; //Field offset: 0x24
	public TargetBuffer targetDepthBuffer; //Field offset: 0x28
	public ClearFlag clearFlags; //Field offset: 0x2C
	[SerializeField]
	private bool passFoldout; //Field offset: 0x30
	private bool isSetup; //Field offset: 0x31
	private bool isExecuting; //Field offset: 0x32
	private RenderTargets currentRenderTarget; //Field offset: 0x38
	private CustomPassVolume owner; //Field offset: 0x70
	private HDCamera currentHDCamera; //Field offset: 0x78
	private MaterialPropertyBlock m_MSAAResolveMPB; //Field offset: 0x80
	[SerializeField]
	private Version m_Version; //Field offset: 0x88

	protected override bool executeInSceneView
	{
		 get { } //Length: 3
	}

	protected float fadeValue
	{
		 get { } //Length: 28
	}

	protected CustomPassInjectionPoint injectionPoint
	{
		 get { } //Length: 26
	}

	public string name
	{
		 get { } //Length: 5
		 set { } //Length: 288
	}

	internal ProfilingSampler profilingSampler
	{
		internal get { } //Length: 237
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.CustomPass.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	protected CustomPass() { }

	protected override void AggregateCullingParameters(ref ScriptableCullingParameters cullingParameters, HDCamera hdCamera) { }

	private void Awake() { }

	protected override void Cleanup() { }

	internal void CleanupPassInternal() { }

	public static DrawRenderersCustomPass CreateDrawRenderersPass(RenderQueueType queue, LayerMask mask, Material overrideMaterial, string overrideMaterialPassName = "Forward", SortingCriteria sorting = 51, ClearFlag clearFlags = 0, TargetBuffer targetColorBuffer = 0, TargetBuffer targetDepthBuffer = 0) { }

	public static FullScreenCustomPass CreateFullScreenPass(Material fullScreenMaterial, TargetBuffer targetColorBuffer = 0, TargetBuffer targetDepthBuffer = 0) { }

	[Obsolete("This Execute signature is obsolete and will be removed in the future. Please use Execute(CustomPassContext) instead")]
	protected override void Execute(ScriptableRenderContext renderContext, CommandBuffer cmd, HDCamera hdCamera, CullingResults cullingResult) { }

	protected override void Execute(CustomPassContext ctx) { }

	internal void ExecuteInternal(RenderGraph renderGraph, HDCamera hdCamera, CullingResults cullingResult, CullingResults cameraCullingResult, in RenderTargets targets, CustomPassVolume owner) { }

	protected virtual void Finalize() { }

	protected override bool get_executeInSceneView() { }

	protected float get_fadeValue() { }

	protected CustomPassInjectionPoint get_injectionPoint() { }

	public string get_name() { }

	internal ProfilingSampler get_profilingSampler() { }

	[Obsolete("GetCameraBuffers is obsolete and will be removed in the future. All camera buffers are now avaliable directly in the CustomPassContext in parameter of the Execute function")]
	protected void GetCameraBuffers(out RTHandle colorBuffer, out RTHandle depthBuffer) { }

	[Obsolete("GetCustomBuffers is obsolete and will be removed in the future. All custom buffers are now avaliable directly in the CustomPassContext in parameter of the Execute function")]
	protected void GetCustomBuffers(out RTHandle colorBuffer, out RTHandle depthBuffer) { }

	[Obsolete("GetNormalBuffer is obsolete and will be removed in the future. Normal buffer is now avaliable directly in the CustomPassContext in parameter of the Execute function")]
	protected RTHandle GetNormalBuffer() { }

	protected RenderQueueRange GetRenderQueueRange(RenderQueueType type) { }

	internal void InternalAggregateCullingParameters(ref ScriptableCullingParameters cullingParameters, HDCamera hdCamera) { }

	private bool IsMSAAEnabled(HDCamera hdCamera) { }

	private RenderTargets ReadRenderTargets(in RenderGraphBuilder builder, in RenderTargets targets) { }

	[IteratorStateMachine(typeof(<RegisterMaterialForInspector>d__55))]
	public override IEnumerable<Material> RegisterMaterialForInspector() { }

	protected void ResolveMSAAColorBuffer(CommandBuffer cmd, HDCamera hdCamera) { }

	protected void ResolveMSAAColorBuffer(CustomPassContext ctx) { }

	public void set_name(string value) { }

	[Obsolete("Use directly CoreUtils.SetRenderTarget with the render target of your choice.")]
	protected void SetCameraRenderTarget(CommandBuffer cmd, bool bindDepth = true, ClearFlag clearFlags = 0) { }

	private void SetCustomPassTarget(CommandBuffer cmd) { }

	[Obsolete("Use directly CoreUtils.SetRenderTarget with the render target of your choice.")]
	protected void SetCustomRenderTarget(CommandBuffer cmd, bool bindDepth = true, ClearFlag clearFlags = 0) { }

	protected void SetRenderTargetAuto(CommandBuffer cmd) { }

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.CustomPass.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.CustomPass.Version>.set_version(Version value) { }

	internal bool WillBeExecuted(HDCamera hdCamera) { }

}

