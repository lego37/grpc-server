namespace Uncapped;

public class ArmyColorsManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UInt32, IntKey`1<CosmeticItem>> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IntKey<CosmeticItem> <Simulation_GameCreated>b__15_0(uint x) { }

	}

	private SignalRouter _signalRouter; //Field offset: 0x10
	private Simulation _simulation; //Field offset: 0x18
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x20
	private StaticGameData _staticData; //Field offset: 0x28
	private UnitManager _unitManager; //Field offset: 0x30
	private SparseDataSet<PerspectiveArmyColors> _perspectiveArmyColors; //Field offset: 0x38
	private IntKey<CosmeticItem>[] _cosmeticArmyColorsKeys; //Field offset: 0x40
	private Boolean[] _cosmeticArmyColorsOverrideFlags; //Field offset: 0x48

	public ArmyColorsManager() { }

	public ArmyMinimapColors GetArmyMinimapColors(uint armyId) { }

	public IntKey<CosmeticItem> GetCosmeticArmyColorsKey(uint armyId) { }

	public Color GetHealthbarColor(uint armyId) { }

	public PerspectiveArmyColors GetPerspectiveArmyColors(uint armyId) { }

	public Color GetTechProgressColor() { }

	public void Init(IGameDependenciesProvider gameDependencies) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	public void OverrideArmyColorCosmetic(uint armyId, IntKey<CosmeticItem> cosmeticKey) { }

	private void SetArmyColorCosmetic(uint armyId, IntKey<CosmeticItem> cosmeticKey) { }

	private void Simulation_GameCreated(object _, GameCreatedEventArgs arg) { }

	public void UpdatePlayerArmyColorCosmetic(SimPlayer player) { }

}

