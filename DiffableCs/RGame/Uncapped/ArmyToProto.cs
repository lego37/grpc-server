namespace Uncapped;

public class ArmyToProto : BaseToProto<ArmySetup, ArmyConfig>
{

	public ArmyToProto() { }

	protected virtual ArmyConfig ToProto(ArmySetup armyStup) { }

}

