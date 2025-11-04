namespace Uncapped.Systems;

public class RepresentativeSystem : IGameplaySystem, ILateUpdateGameSystem, IRepresentativeQuery
{
	private SparseDataSet<Representative> _activeRep; //Field offset: 0x10
	private IDirectionalSectorQuery _directionalSector; //Field offset: 0x18
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x20
	private EventHandleManager _eventHandleManager; //Field offset: 0x28
	private UnitManager _unitManager; //Field offset: 0x30
	private Simulation _sim; //Field offset: 0x38
	private SignalRouter _router; //Field offset: 0x40

	public RepresentativeSystem(IGameDependenciesProvider deps) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void DebugDrawUpdate() { }

	private void PromoteToRep(IEventOwner candidate, bool inNewSituation) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs e) { }

	private Representative TransferRepToNextRep(uint parentEventOwnerTransferOut) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override void Uncapped.Systems.ILateUpdateGameSystem.LateUpdate() { }

	private override bool Uncapped.Systems.IRepresentativeQuery.IsRepresentative(IEventOwner eventOwner) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs e) { }

}

