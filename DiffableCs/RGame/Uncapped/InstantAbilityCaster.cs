namespace Uncapped;

public class InstantAbilityCaster : AbilityCaster
{
	private UnitManager _unitManager; //Field offset: 0x38

	public virtual bool CanTargetUnits
	{
		 get { } //Length: 3
	}

	public InstantAbilityCaster(AbilityGroup abilityGroup, CursorManager cursorProvider, UnitManager unitManager) { }

	public virtual bool get_CanTargetUnits() { }

	private CasterInputResult ProcessInput(UnitSelectionSet selectionSet, bool previewOnly) { }

	public virtual CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 mapPosition, bool previewOnly) { }

	public virtual CasterInputResult ProcessPointerInput(UnitSelectionSet selectionSet, Vector2 position, bool previewOnly) { }

}

