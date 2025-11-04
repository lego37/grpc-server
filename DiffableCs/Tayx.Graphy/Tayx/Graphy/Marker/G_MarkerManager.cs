namespace Tayx.Graphy.Marker;

public class G_MarkerManager : MonoBehaviour, IMovable, IModifiableState
{
	private GraphyManager m_graphyManager; //Field offset: 0x20
	private int m_resolution; //Field offset: 0x28
	private RectTransform m_rectTransform; //Field offset: 0x30
	private ModuleState m_previousModuleState; //Field offset: 0x38
	private ModuleState m_currentModuleState; //Field offset: 0x3C
	private G_GraphShader m_shaderGraph; //Field offset: 0x40
	[SerializeField]
	private Image m_imageGraph; //Field offset: 0x48
	[SerializeField]
	private Shader ShaderFull; //Field offset: 0x50

	public G_MarkerManager() { }

	private void Awake() { }

	private void Init() { }

	public void RefreshParameters() { }

	public void RestorePreviousState() { }

	public override void SetPosition(ModulePosition newModulePosition) { }

	public override void SetState(ModuleState state, bool silentUpdate = false) { }

	private void Start() { }

	public void UpdateGraphData(IReadOnlyCollection<Single> graphData, Vector2 minMaxValue) { }

	public void UpdateParameters() { }

}

