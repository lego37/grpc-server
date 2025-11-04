namespace Uncapped;

public class CreateUnitCommand : ICommand
{
	private CreateEntityAction _createAction; //Field offset: 0x10

	public CreateUnitCommand(IntKey<UnitType> typeToCreate, uint armyId, Vector3 position, Quaternion rotation, Perspective mapPerspective, List<UnitSetupData> unitSetupData = null) { }

	public override InputAction ToProto() { }

}

