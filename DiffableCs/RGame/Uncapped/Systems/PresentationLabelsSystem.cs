namespace Uncapped.Systems;

public class PresentationLabelsSystem : IGameplaySystem
{
	private Simulation _simulation; //Field offset: 0x10
	private PresentationLabelCache _labelCache; //Field offset: 0x18
	private UnitManager _unitManager; //Field offset: 0x20
	private PresentationComponentBuffers _presentationComponentBuffers; //Field offset: 0x28
	private NativeEntityIdSet _trackedEntities; //Field offset: 0x30
	private ComponentBuffer<CachedLabelSet`1<PresentationLabelType>> _currentPresentationLabels; //Field offset: 0x38
	private ComponentBuffer<CachedLabelSet`1<PresentationLabelType>> _previousPresentationLabels; //Field offset: 0x40
	private List<AddPresentationLabelSignal> _accumulatedSignals; //Field offset: 0x48
	private List<UInt32> _changingIds; //Field offset: 0x50
	private List<UInt32> _pendingIds; //Field offset: 0x58

	public PresentationLabelsSystem(IGameDependenciesProvider deps) { }

	private void ClearVolatile() { }

	private void OnAddPresentationLabel(AddPresentationLabelSignal signal) { }

	private void OnSimFrameUpdated(object sender, FrameUpdatedEventArgs ev) { }

	private void OnUnitsInitialized(object sender, UnitEventArgs ev) { }

	private void OnUnitsReleased(object sender, UnitEventArgs ev) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

}

