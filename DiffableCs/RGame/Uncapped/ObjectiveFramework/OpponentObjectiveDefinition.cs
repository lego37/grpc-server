namespace Uncapped.ObjectiveFramework;

[CreateAssetMenu(fileName = "OpponentObjectiveDefinition", menuName = "ObjectiveFramework/Opponent Objective Definition", order = 1)]
[Inspectable]
public class OpponentObjectiveDefinition : ObjectiveDefinition
{
	internal struct UnitTypeProductionDef
	{
		public UnitDefinition UnitType; //Field offset: 0x0
		public uint UnitCount; //Field offset: 0x8

	}

	public MapMarkerDef SpawnLocation; //Field offset: 0x50
	public UnitTypeProductionDef[] UnitsToProduce; //Field offset: 0x58
	public bool ShouldUnitsAttackLocation; //Field offset: 0x60
	public MapMarkerDef AttackLocation; //Field offset: 0x68

	public OpponentObjectiveDefinition() { }

}

