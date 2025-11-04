namespace Uncapped;

public class PingGroundCaster : PlayerGroundCaster
{
	private SignalRouter _signalRouter; //Field offset: 0x58
	private MapSystem _mapSystem; //Field offset: 0x60
	private IntKey<PingType> _pingType; //Field offset: 0x68

	public PingGroundCaster(AbilityGroup abilityGroup, CursorManager cursorProvider, Simulation simulation, UnitManager unitManager, SignalRouter signalRouter, MapSystem mapSystem) { }

	public virtual CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 position, bool previewOnly) { }

}

