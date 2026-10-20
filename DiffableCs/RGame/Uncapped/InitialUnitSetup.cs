namespace Uncapped;

public class InitialUnitSetup
{
	public IntKey<UnitType> EntityUnitType; //Field offset: 0x10
	public uint ArmyId; //Field offset: 0x14
	public Vector3 Location; //Field offset: 0x18
	public Quaternion Rotation; //Field offset: 0x24
	[SerializeReference]
	public List<UnitMetaData> UnitSetupData; //Field offset: 0x38

	public InitialUnitSetup(Vector3 location, Quaternion rotation, IntKey<UnitType> unitType, uint armyId) { }

	public static InitialUnitSetup Create(Unit unit) { }

}

