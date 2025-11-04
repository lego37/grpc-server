namespace UnityEngine.Rendering.HighDefinition.Compositor;

[AddComponentMenu(null)]
[ExecuteAlways]
internal class CompositionManager : MonoBehaviour
{
	internal enum AlphaChannelSupport
	{
		None = 0,
		Rendering = 1,
		RenderingAndPostProcessing = 2,
	}

	internal enum OutputDisplay
	{
		Display1 = 0,
		Display2 = 1,
		Display3 = 2,
		Display4 = 3,
		Display5 = 4,
		Display6 = 5,
		Display7 = 6,
		Display8 = 7,
	}

	private static CompositionManager s_CompositorInstance; //Field offset: 0x0
	private static Color s_TransparentBlack; //Field offset: 0x8
	private static string s_CompositorGlobalVolumeName; //Field offset: 0x18
	private static HDRenderPipelineGlobalSettings m_globalSettings; //Field offset: 0x20
	[SerializeField]
	private bool m_Enable; //Field offset: 0x20
	[SerializeField]
	private Material m_Material; //Field offset: 0x28
	[SerializeField]
	private OutputDisplay m_OutputDisplay; //Field offset: 0x30
	[SerializeField]
	private List<CompositorLayer> m_InputLayers; //Field offset: 0x38
	internal AlphaChannelSupport m_AlphaSupport; //Field offset: 0x40
	internal float timeSinceLastRepaint; //Field offset: 0x44
	[SerializeField]
	private Shader m_Shader; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private CompositionProfile m_CompositionProfile; //Field offset: 0x50
	[SerializeField]
	private Camera m_OutputCamera; //Field offset: 0x58
	internal bool m_ShaderPropertiesAreDirty; //Field offset: 0x60
	internal Matrix4x4 m_ViewProjMatrix; //Field offset: 0x64
	internal Matrix4x4 m_ViewProjMatrixFlipped; //Field offset: 0xA4
	internal GameObject m_CompositorGameObject; //Field offset: 0xE8
	internal MaterialPropertyBlock fullscreenProperties; //Field offset: 0xF0
	private ShaderVariablesGlobal m_ShaderVariablesGlobalCB; //Field offset: 0xF8
	private int m_RecorderTempRT; //Field offset: 0xC68

	public AlphaChannelSupport alphaSupport
	{
		 get { } //Length: 4
	}

	public float aspectRatio
	{
		 get { } //Length: 435
	}

	public bool enableInternal
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool enableOutput
	{
		 get { } //Length: 293
		 set { } //Length: 1029
	}

	public List<CompositorLayer> layers
	{
		 get { } //Length: 5
	}

	public int numLayers
	{
		 get { } //Length: 65
	}

	public Camera outputCamera
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public CompositionProfile profile
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public Shader shader
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public bool shaderPropertiesAreDirty
	{
		 set { } //Length: 5
	}

	private static CompositionManager() { }

	public CompositionManager() { }

	public void AddInputFilterAtLayer(CompositionFilter filter, int index) { }

	public void AddNewLayer(int index, LayerType type = 0) { }

	public static Camera CreateCamera(string cameraName) { }

	private void CustomRender(ScriptableRenderContext context, HDCamera camera) { }

	public void DeleteLayerRTs() { }

	public void DropCompositorCamera() { }

	public AlphaChannelSupport get_alphaSupport() { }

	public float get_aspectRatio() { }

	public bool get_enableInternal() { }

	public bool get_enableOutput() { }

	public List<CompositorLayer> get_layers() { }

	public int get_numLayers() { }

	public Camera get_outputCamera() { }

	public CompositionProfile get_profile() { }

	public Shader get_shader() { }

	public static Vector4 GetAlphaScaleAndBiasForCamera(HDCamera hdCamera) { }

	private int GetBaseLayerForSubLayerAtIndex(int index) { }

	internal static RenderTexture GetClearDepthForStackedCamera(HDCamera hdCamera) { }

	internal static Texture GetClearTextureForStackedCamera(HDCamera hdCamera) { }

	public static CompositionManager GetInstance() { }

	public string GetNewSubLayerName(int index, LayerType type = 0) { }

	private int GetNumChildrenForLayerAtIndex(int indx) { }

	public RenderTexture GetRenderTarget(int indx) { }

	public static Camera GetSceneCamera() { }

	private static string GetSubLayerName(int count) { }

	public void Init() { }

	private void InternalRender(ScriptableRenderContext cntx) { }

	public bool IsOutputLayer(int layerID) { }

	internal bool IsThisCameraShared(Camera camera) { }

	private void LateUpdate() { }

	public void OnAfterAssemblyReload() { }

	private void OnDestroy() { }

	public void OnDisable() { }

	public void OnEnable() { }

	private void OnValidate() { }

	internal static void RegisterCustomPasses() { }

	public void RemoveLayerAtIndex(int indx) { }

	public void ReorderChildren(int oldIndex, int newIndex) { }

	public void Repaint() { }

	private void ResizeCallback(ScriptableRenderContext cntx, List<Camera> cameras) { }

	public bool RuntimeCheck() { }

	public void set_enableInternal(bool value) { }

	public void set_enableOutput(bool value) { }

	public void set_outputCamera(Camera value) { }

	public void set_profile(CompositionProfile value) { }

	public void set_shader(Shader value) { }

	public void set_shaderPropertiesAreDirty(bool value) { }

	public void SetLayerRenderTargets() { }

	public void SetNewCompositionShader() { }

	public void SetupCompositionMaterial() { }

	private void SetupCompositorConstants() { }

	private void SetupCompositorLayers(bool allowUndo = true) { }

	private void SetupGlobalCompositorVolume() { }

	public void SetupLayerPriorities() { }

	private void Start() { }

	internal static void UnRegisterCustomPasses() { }

	public void UpdateDisplayNumber() { }

	public void UpdateLayerSetup() { }

	private bool ValidateAndFixRuntime() { }

	private bool ValidateCompositionShader() { }

	public bool ValidateLayerListOrder(int oldIndex, int newIndex) { }

	private bool ValidateMainCompositorCamera() { }

	private bool ValidatePipeline() { }

	private bool ValidateProfile() { }

}

