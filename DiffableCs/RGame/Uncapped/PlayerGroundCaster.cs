namespace Uncapped;

public abstract class PlayerGroundCaster : TargetAbilityCaster
{
	protected Simulation _simulation; //Field offset: 0x50

	public virtual bool CanTargetUnits
	{
		 get { } //Length: 3
	}

	protected PlayerGroundCaster(AbilityGroup abilityGroup, CursorManager cursorProvider, Simulation simulation, UnitManager unitManager) { }

	public virtual bool get_CanTargetUnits() { }

	public virtual CasterInputResult ProcessPointerInput(UnitSelectionSet selectionSet, Vector2 position, bool previewOnly) { }

}

