namespace Uncapped.Systems;

public class SelectionCircleSystem : IGameplaySystem
{
	private SparseDataSet<SelectionComponent> _selectionComponentBuffer; //Field offset: 0x10
	private UnitSelector _unitSelector; //Field offset: 0x18
	private Simulation _simulation; //Field offset: 0x20

	public SelectionCircleSystem(IGameDependenciesProvider deps) { }

	private TargetState ComputeTargetState(uint entityId) { }

	private SelectionState ComputeUnitSelectionState(uint entityId) { }

	private void ComputeUnitStates() { }

	private void ResetSelectionCircleVisuals(SelectionComponent selectionComponent) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs e) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs e) { }

	private void UpdatePreviewSelectionCircleVisual(PreviewSelectionCircle previewCircle, bool isPreviewed, bool pendingTargetConfirmation, bool isFriendly, ConfirmationColor targetEffectColor) { }

	public void UpdateSelectionAndPreviewCircleVisuals() { }

	private void UpdateSelectionCircleVisual(SelectionCircle selectionCircle, bool isSelected, bool isTargeted, bool isFriendly, ConfirmationColor targetEffectColor) { }

}

