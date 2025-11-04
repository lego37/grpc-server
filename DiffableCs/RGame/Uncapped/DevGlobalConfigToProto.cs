namespace Uncapped;

public class DevGlobalConfigToProto : OverrideToProto<GlobalConfigDefinition, GlobalConfig>
{
	public int GameLengthOverride; //Field offset: 0x18
	public int StartingAmountPrimaryResource; //Field offset: 0x1C
	public int StartingAmountSecondaryResource; //Field offset: 0x20

	public DevGlobalConfigToProto() { }

	protected virtual GlobalConfig ToProto(GlobalConfigDefinition globalConfig) { }

}

