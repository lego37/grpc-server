namespace Drawing;

[AddComponentMenu(null)]
[ExecuteAlways]
public class DrawingManager : MonoBehaviour
{
	private static List<IDrawGizmos> gizmoDrawers; //Field offset: 0x0
	private static DrawingManager _instance; //Field offset: 0x8
	public static bool allowRenderToRenderTextures; //Field offset: 0x10
	public static bool drawToAllCameras; //Field offset: 0x11
	public DrawingData gizmos; //Field offset: 0x20
	private bool framePassed; //Field offset: 0x28
	private int lastFrameCount; //Field offset: 0x2C
	private bool builtGizmos; //Field offset: 0x30
	[SerializeField]
	private bool actuallyEnabled; //Field offset: 0x31
	private RedrawScope previousFrameRedrawScope; //Field offset: 0x38
	private CommandBuffer commandBuffer; //Field offset: 0x48
	private DetectedRenderPipeline detectedRenderPipeline; //Field offset: 0x50
	private Dictionary<Type, Boolean> typeToGizmosEnabled; //Field offset: 0x58

	public static DrawingManager instance
	{
		 get { } //Length: 309
	}

	private bool use3dGizmos
	{
		private get { } //Length: 3
	}

	private static DrawingManager() { }

	public DrawingManager() { }

	private void BeginFrameRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	private void CheckFrameTicking() { }

	private void DrawGizmos(bool usingRenderPipeline) { }

	private void EndCameraRendering(ScriptableRenderContext context, Camera camera) { }

	internal void ExecuteCustomRenderPass(ScriptableRenderContext context, Camera camera) { }

	public static DrawingManager get_instance() { }

	private bool get_use3dGizmos() { }

	public static CommandBuilder GetBuilder(bool renderInGame = false) { }

	public static CommandBuilder GetBuilder(RedrawScope redrawScope, bool renderInGame = false) { }

	public static CommandBuilder GetBuilder(Hasher hasher, RedrawScope redrawScope = null, bool renderInGame = false) { }

	public static RedrawScope GetRedrawScope() { }

	public static void Init() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnUpdate() { }

	private void PostRender(Camera camera) { }

	private void RefreshRenderPipelineMode() { }

	public static void Register(IDrawGizmos item) { }

	private void RemoveDestroyedGizmoDrawers() { }

	private bool ShouldDrawGizmos(object obj) { }

	private void Submit(Camera camera, CommandBuffer cmd, bool usingRenderPipeline, bool allowCameraDefault) { }

	internal void SubmitFrame(Camera camera, CommandBuffer cmd, bool usingRenderPipeline) { }

}

