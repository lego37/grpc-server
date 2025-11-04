//Type is in global namespace

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class HDCameraUI : MonoBehaviour
{
	internal enum CompositingMode
	{
		Automatic = 0,
		Custom = 1,
	}

	public struct RenderingData
	{
		public HDCamera hdCamera; //Field offset: 0x0

	}

	internal enum TargetCamera
	{
		Main = 0,
		All = 1,
		Layer = 2,
		Specific = 3,
	}

	private static readonly int BloomTexId; //Field offset: 0x0
	[Tooltip("Select which layer mask to use to render the UI.")]
	public LayerMask UiLayerMask; //Field offset: 0x20
	[Tooltip("Draw all elements in this layer separately to apply bloom to UI")]
	public LayerMask UiBloomLayerMask; //Field offset: 0x24
	[Tooltip("Select in which order the UI cameras are composited, higher priority will be executed earliest.")]
	public float Priority; //Field offset: 0x28
	[Tooltip("Select how the UI will be composited. Custom requires a material with a fullscreen shader. Manual let's you do the compositing in C# manually using the after and before UI rendering events.")]
	public CompositingMode CameraCompositingMode; //Field offset: 0x2C
	[Tooltip("Apply a post process effect on the UI buffer. The shader must be compatible with Graphics.Blit().")]
	public Material CompositingMaterial; //Field offset: 0x30
	public int CompositingMaterialPass; //Field offset: 0x38
	private RenderTexture internalRenderTexture; //Field offset: 0x40
	private RTHandle _bloomElementRt; //Field offset: 0x48
	private RTHandle _bloomEffectRt; //Field offset: 0x50
	private RTHandle _uiRenderingResult; //Field offset: 0x58
	[Tooltip("Specifies the graphics format to use when rendering the UI.")]
	public GraphicsFormat GraphicsFormat; //Field offset: 0x60
	public Material BloomComposition; //Field offset: 0x68
	public UiBloomParameters BloomParameters; //Field offset: 0x70
	public bool EnableBloom; //Field offset: 0x78
	private UiBloom _uiBloom; //Field offset: 0x80
	public TargetCamera TargetCameraType; //Field offset: 0x88
	public LayerMask TargetCameraLayer; //Field offset: 0x8C
	public Camera TargetCameraObject; //Field offset: 0x90
	[CompilerGenerated]
	private Action BeforeUIRendering; //Field offset: 0x98
	[CompilerGenerated]
	private Action AfterUIRendering; //Field offset: 0xA0
	public RTHandle SceneRenderingResult; //Field offset: 0xA8
	internal RenderingData currrentRenderingData; //Field offset: 0xB0
	[SerializeField]
	internal bool showAdvancedSettings; //Field offset: 0xB8
	[SerializeField]
	private Shader blitWithBlending; //Field offset: 0xC0
	internal Camera attachedCamera; //Field offset: 0xC8
	private HDAdditionalCameraData data; //Field offset: 0xD0
	private ShaderTagId[] hdTransparentPassNames; //Field offset: 0xD8
	private ProfilingSampler cullingSampler; //Field offset: 0xE0
	private ProfilingSampler uiCameraStackingSampler; //Field offset: 0xE8
	private ProfilingSampler copyToCameraTargetSampler; //Field offset: 0xF0
	private ProfilingSampler initTransparentUIBackgroundSampler; //Field offset: 0xF8
	private ProfilingSampler _uiBloomSampler; //Field offset: 0x100

	public event Action AfterUIRendering
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public event Action BeforeUIRendering
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	internal bool IsActive
	{
		internal get { } //Length: 170
	}

	public RenderTexture RenderTexture
	{
		 get { } //Length: 381
		 set { } //Length: 108
	}

	public RenderTexture UiRenderingResult
	{
		 get { } //Length: 15
	}

	private static HDCameraUI() { }

	public HDCameraUI() { }

	[CompilerGenerated]
	public void add_AfterUIRendering(Action value) { }

	[CompilerGenerated]
	public void add_BeforeUIRendering(Action value) { }

	private void AllocateTargets() { }

	private bool CullUI(CommandBuffer cmd, ScriptableRenderContext ctx, Camera camera, LayerMask layer, out Nullable<CullingResults>& results) { }

	internal void DoRenderUI(ScriptableRenderContext ctx, CommandBuffer cmd) { }

	internal bool get_IsActive() { }

	public RenderTexture get_RenderTexture() { }

	public RenderTexture get_UiRenderingResult() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public void ReleaseTargets() { }

	[CompilerGenerated]
	public void remove_AfterUIRendering(Action value) { }

	[CompilerGenerated]
	public void remove_BeforeUIRendering(Action value) { }

	private void RenderUI(CommandBuffer cmd, ScriptableRenderContext ctx, Camera camera, LayerMask layer, CullingResults cullingResults) { }

	public void set_RenderTexture(RenderTexture value) { }

	private void StoreHDCamera(ScriptableRenderContext ctx, HDCamera hdCamera) { }

	private void UpdateRenderTexture(Camera camera) { }

}

