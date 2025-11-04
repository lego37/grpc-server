namespace MagicaCloth2;

public class ClothManager : IManager, IDisposable, IValid
{
	private static readonly ProfilerMarker startClothUpdateMainProfiler; //Field offset: 0x0
	private static readonly ProfilerMarker startClothUpdateScheduleProfiler; //Field offset: 0x8
	internal HashSet<ClothProcess> clothSet; //Field offset: 0x10
	internal HashSet<ClothProcess> boneClothSet; //Field offset: 0x18
	internal HashSet<ClothProcess> meshClothSet; //Field offset: 0x20
	private Dictionary<Int32, Boolean> animatorVisibleDict; //Field offset: 0x28
	private Dictionary<Int32, Boolean> rendererVisibleDict; //Field offset: 0x30
	private JobHandle masterJob; //Field offset: 0x38
	private bool isValid; //Field offset: 0x48

	private static ClothManager() { }

	public ClothManager() { }

	internal int AddCloth(ClothProcess cprocess, in ClothParameters clothParams) { }

	private bool CheckRendererVisible(List<Renderer> renderers) { }

	internal bool CheckVisible(Animator ani, List<Renderer> renderers) { }

	private void ClearMasterJob() { }

	internal void ClearVisibleDict() { }

	private void CompleteMasterJob() { }

	public override void Dispose() { }

	private void EarlyClothUpdate() { }

	public override void EnterdEditMode() { }

	public override void InformationLog(StringBuilder allsb) { }

	public override void Initialize() { }

	public override bool IsValid() { }

	internal void RemoveCloth(ClothProcess cprocess) { }

	private void StartClothUpdate() { }

}

