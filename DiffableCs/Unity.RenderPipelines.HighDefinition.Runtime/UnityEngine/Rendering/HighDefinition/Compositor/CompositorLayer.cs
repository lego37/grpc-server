namespace UnityEngine.Rendering.HighDefinition.Compositor;

internal class CompositorLayer
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_0
	{
		public CompositorLayer targetLayer; //Field offset: 0x10
		public AOVRequestBufferAllocator <>9__0; //Field offset: 0x18

		public <>c__DisplayClass83_0() { }

		internal RTHandle <SetupLayerCamera>b__0(AOVBuffers bufferId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_1
	{
		public int indexLocalCopy; //Field offset: 0x10
		public <>c__DisplayClass83_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass83_1() { }

		internal void <SetupLayerCamera>b__1(CommandBuffer cmd, List<RTHandle> textures, RenderOutputProperties properties) { }

	}

	internal enum LayerType
	{
		Camera = 0,
		Video = 1,
		Image = 2,
	}

	internal enum OutputTarget
	{
		CompositorLayer = 0,
		CameraStack = 1,
	}

	internal enum ResolutionScale
	{
		Full = 1,
		Half = 2,
		Quarter = 4,
	}

	internal enum UIColorBufferFormat
	{
		R11G11B10 = 74,
		R16G16B16A16 = 48,
		R32G32B32A32 = 52,
	}

	private static readonly String[] k_AOVNames; //Field offset: 0x0
	[SerializeField]
	private string m_LayerName; //Field offset: 0x10
	[SerializeField]
	private OutputTarget m_OutputTarget; //Field offset: 0x18
	[SerializeField]
	private bool m_ClearDepth; //Field offset: 0x1C
	[SerializeField]
	private bool m_ClearAlpha; //Field offset: 0x1D
	[SerializeField]
	private Renderer m_OutputRenderer; //Field offset: 0x20
	[SerializeField]
	private LayerType m_Type; //Field offset: 0x28
	[SerializeField]
	private Camera m_Camera; //Field offset: 0x30
	[SerializeField]
	private VideoPlayer m_InputVideo; //Field offset: 0x38
	[SerializeField]
	private Texture m_InputTexture; //Field offset: 0x40
	[SerializeField]
	private BackgroundFitMode m_BackgroundFit; //Field offset: 0x48
	[SerializeField]
	private ResolutionScale m_ResolutionScale; //Field offset: 0x4C
	[SerializeField]
	private UIColorBufferFormat m_ColorBufferFormat; //Field offset: 0x50
	[SerializeField]
	private bool m_OverrideAntialiasing; //Field offset: 0x54
	[SerializeField]
	private AntialiasingMode m_Antialiasing; //Field offset: 0x58
	[SerializeField]
	private bool m_OverrideClearMode; //Field offset: 0x5C
	[SerializeField]
	private ClearColorMode m_ClearMode; //Field offset: 0x60
	[SerializeField]
	private bool m_OverrideCullingMask; //Field offset: 0x64
	[SerializeField]
	private LayerMask m_CullingMask; //Field offset: 0x68
	[SerializeField]
	private bool m_OverrideVolumeMask; //Field offset: 0x6C
	[SerializeField]
	private LayerMask m_VolumeMask; //Field offset: 0x70
	[SerializeField]
	private int m_LayerPositionInStack; //Field offset: 0x74
	[SerializeField]
	private List<CompositionFilter> m_InputFilters; //Field offset: 0x78
	[SerializeField]
	private MaterialSharedProperty m_AOVBitmask; //Field offset: 0x80
	[SerializeField]
	private Dictionary<String, Int32> m_AOVMap; //Field offset: 0x88
	private List<RTHandle> m_AOVHandles; //Field offset: 0x90
	[SerializeField]
	private List<RenderTexture> m_AOVRenderTargets; //Field offset: 0x98
	private RTHandle m_RTHandle; //Field offset: 0xA0
	[SerializeField]
	private RenderTexture m_RenderTarget; //Field offset: 0xA8
	[SerializeField]
	private RTHandle m_AOVTmpRTHandle; //Field offset: 0xB0
	[SerializeField]
	private bool m_ClearsBackGround; //Field offset: 0xB8
	[SerializeField]
	private bool m_Show; //Field offset: 0xB9
	[SerializeField]
	private Camera m_LayerCamera; //Field offset: 0xC0
	[SerializeField]
	private float m_AlphaMin; //Field offset: 0xC8
	[SerializeField]
	private float m_AlphaMax; //Field offset: 0xCC

	public float aspectRatio
	{
		 get { } //Length: 620
	}

	public Camera camera
	{
		 get { } //Length: 8
	}

	public bool clearsBackGround
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public bool enabled
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public bool hasLayerOverrides
	{
		 get { } //Length: 26
	}

	internal bool isUsingACameraClone
	{
		internal get { } //Length: 57
	}

	public string name
	{
		 get { } //Length: 5
	}

	public OutputTarget outputTarget
	{
		 get { } //Length: 4
	}

	public int pixelHeight
	{
		 get { } //Length: 598
	}

	public int pixelWidth
	{
		 get { } //Length: 598
	}

	public Camera sourceCamera
	{
		 get { } //Length: 5
	}

	private static CompositorLayer() { }

	private CompositorLayer() { }

	private static T AddComponent(GameObject go, bool allowUndo = false) { }

	public void AddInputFilter(CompositionFilter filter) { }

	internal void CopyInternalCameraData() { }

	public static CompositorLayer CreateOutputLayer(string layerName) { }

	public static CompositorLayer CreateStackLayer(LayerType type = 0, string layerName = "New Layer") { }

	public void Destroy() { }

	public void DestroyCameras() { }

	public void DestroyRT() { }

	private static float EnumToScale(ResolutionScale scale) { }

	public float get_aspectRatio() { }

	public Camera get_camera() { }

	public bool get_clearsBackGround() { }

	public bool get_enabled() { }

	public bool get_hasLayerOverrides() { }

	internal bool get_isUsingACameraClone() { }

	public string get_name() { }

	public OutputTarget get_outputTarget() { }

	public int get_pixelHeight() { }

	public int get_pixelWidth() { }

	public Camera get_sourceCamera() { }

	public RenderTexture GetRenderTarget(bool allowAOV = true, bool alwaysShow = false) { }

	public void Init(string layerID = "", bool allowUndo = false) { }

	public void set_clearsBackGround(bool value) { }

	public void set_enabled(bool value) { }

	public void SetAdditionalLayerData() { }

	public void SetLayerMaskOverrides() { }

	public void SetPriotiry(float priority) { }

	public void SetupClearColor() { }

	public void SetupLayerCamera(CompositorLayer targetLayer, int layerPositionInStack) { }

	public void Update() { }

	public void UpdateOutputCamera() { }

	public bool Validate() { }

	public bool ValidateRTSize(int referenceWidth, int referenceHeight) { }

}

