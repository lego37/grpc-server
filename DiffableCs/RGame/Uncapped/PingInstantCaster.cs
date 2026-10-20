namespace Uncapped;

public class PingInstantCaster : InstantAbilityCaster
{
	private Simulation _simulation; //Field offset: 0x40
	private SignalRouter _signalRouter; //Field offset: 0x48
	private MapSystem _mapSystem; //Field offset: 0x50
	private IntKey<PingType> _pingType; //Field offset: 0x58

	public PingInstantCaster(AbilityGroup abilityGroup, CursorManager cursorProvider, UnitManager unitManager, Simulation simulation, SignalRouter signalRouter, MapSystem mapSystem) { }

	private CasterInputResult ProcessInput(bool previewOnly) { }

	public virtual CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 position, bool previewOnly) { }

	public virtual CasterInputResult ProcessPointerInput(UnitSelectionSet selectionSet, Vector2 position, bool previewOnly) { }

}

