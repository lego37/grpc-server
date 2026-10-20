namespace Uncapped.Systems;

public class UnitFadeSystem : IGameplaySystem
{
	private UnitFadeSystemSettings _settings; //Field offset: 0x10
	private Simulation _simulation; //Field offset: 0x18
	private SignalRouter _signalRouter; //Field offset: 0x20
	private PresentationComponentBuffers _presentationComponentBuffers; //Field offset: 0x28
	private PresentationLabelCache _presentationLabelCache; //Field offset: 0x30
	private ComponentBuffer<UnitFadeRecord> _fadeRecords; //Field offset: 0x38
	private SparseDataSet<IReadOnlyList`1<MaterialPropertyEffectComponent>> _unitMaterials; //Field offset: 0x40

	public UnitFadeSystem(IGameDependenciesProvider deps) { }

	private void ApplyFadeFactorToMaterial(uint entityId, float fadeFactor) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs args) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs args) { }

}

