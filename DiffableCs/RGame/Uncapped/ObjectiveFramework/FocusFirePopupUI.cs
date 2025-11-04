namespace Uncapped.ObjectiveFramework;

public class FocusFirePopupUI : TargetedPopupUIBase
{
	private class InvolvedUnitCache
	{
		public uint UnitId; //Field offset: 0x10
		public SimCommandCache CommandCache; //Field offset: 0x14
		public bool HasEngagedTarget; //Field offset: 0x1C
		public bool TempMarker; //Field offset: 0x1D

		public InvolvedUnitCache() { }

		public void CacheCommand(SimCommand command) { }

		public bool MatchCommand(SimCommand command) { }

	}

	private struct SimCommandCache
	{
		public uint AbilityId; //Field offset: 0x0
		public uint Target; //Field offset: 0x4

	}

	private Dictionary<UInt32, InvolvedUnitCache> _unitsInvolved; //Field offset: 0xA0
	private IntKey<Ability> _refAbility; //Field offset: 0xA8
	private List<UInt32> _unitIdRemoveCache; //Field offset: 0xB0

	public uint Target
	{
		 get { } //Length: 4
	}

	public FocusFirePopupUI(TargetedPopupUIProperties properties, TargetedPopupUIDependencies deps, Transform targetTransform, uint target, List<UInt32> unitsInvolved, IntKey<Ability> refAbility) { }

	public void AddUnitsInvolved(List<UInt32> newUnits) { }

	public uint get_Target() { }

	public virtual bool KeepAlive() { }

	public virtual void Release() { }

	private void RemoveUnits() { }

	private bool ShouldRemoveUnit(InvolvedUnitCache unit) { }

}

