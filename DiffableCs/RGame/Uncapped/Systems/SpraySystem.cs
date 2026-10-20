namespace Uncapped.Systems;

public class SpraySystem : IGameplaySystem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public SpraySystem <>4__this; //Field offset: 0x10
		public uint armyId; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal void <OnSpray>b__0() { }

	}

	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x10
	private IGameObjectPool _gameObjectPool; //Field offset: 0x18
	private Simulation _simulation; //Field offset: 0x20
	private SpraySystemSettings _settings; //Field offset: 0x28
	private SparseDataSet<GameObject> _cosmeticArmySpray; //Field offset: 0x30
	private Queue<SprayFadeController>[] _existingSprays; //Field offset: 0x38

	public SpraySystem(IGameDependenciesProvider deps) { }

	public GameObject GetSprayTemplate(SimPlayer player) { }

	public bool IsOverlappingExistingSpray(Vector3 position) { }

	private void OnSpray(SpraySignal spraySignal) { }

	private void Simulation_GameCreated(object _, GameCreatedEventArgs arg) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

}

