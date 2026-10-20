namespace Uncapped;

public class UnitDamageTestToProto : BaseToProto<ArmySetup, ArmyConfig>
{
	public float AttackerHealthMultipler; //Field offset: 0x10

	public UnitDamageTestToProto() { }

	private void AddModifiers(ref ArmyConfig armyConfig) { }

	protected virtual ArmyConfig ToProto(ArmySetup armySetup) { }

}

