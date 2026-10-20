namespace Uncapped.UI;

public class Unit3DRenderer
{
	private Transform _unitRoot; //Field offset: 0x10
	private Render3DUnitConfig _renderConfig; //Field offset: 0x18
	private UnitPoolManager _unitPool; //Field offset: 0x20
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x28
	private List<PreviousLayer> _previousLayers; //Field offset: 0x30
	private List<GameObject> _hiddenGameObjects; //Field offset: 0x38
	[CompilerGenerated]
	private Unit <Unit>k__BackingField; //Field offset: 0x40

	public private Unit Unit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Unit3DRenderer(Transform unitRoot, Render3DUnitConfig renderConfig, UnitPoolManager unitPool, IStaticGameDataProvider staticGameDataProvider) { }

	[CompilerGenerated]
	private bool <RenderUnit>b__11_0(Renderer r) { }

	public void CleanupUnit() { }

	[CompilerGenerated]
	public Unit get_Unit() { }

	public void RenderUnit(UnitPreviewParameters previewParams) { }

	[CompilerGenerated]
	private void set_Unit(Unit value) { }

	public void UpdateRenderUnitArmyColor(UnitPreviewParameters previewParams) { }

}

