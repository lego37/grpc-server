namespace Uncapped;

public class FTUEGlobalConfigToProto : OverrideToProto<GlobalConfigDefinition, GlobalConfig>
{
	public int GameLengthOverride; //Field offset: 0x18
	public int StartingAmountPrimaryResource; //Field offset: 0x1C
	public int StartingAmountSecondaryResource; //Field offset: 0x20
	public int SupplyCapacity; //Field offset: 0x24
	public int HqHealthIncreasePerSupply; //Field offset: 0x28
	public int WorkerBuildTime; //Field offset: 0x2C
	public int CallForHelpDistance; //Field offset: 0x30
	public int MaxFollowDistance; //Field offset: 0x34

	public FTUEGlobalConfigToProto() { }

	protected virtual GlobalConfig ToProto(GlobalConfigDefinition globalConfig) { }

}

