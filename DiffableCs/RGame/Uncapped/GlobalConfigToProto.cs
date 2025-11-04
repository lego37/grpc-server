namespace Uncapped;

public class GlobalConfigToProto : BaseToProto<GlobalConfigDefinition, GlobalConfig>
{
	public bool AiAutoJoin; //Field offset: 0x10
	public bool ShowDynamicTutorial; //Field offset: 0x11
	public bool AllowSkippingPregameCountdown; //Field offset: 0x12
	public bool Player0AlwaysWinBalanceOfPower; //Field offset: 0x13

	public GlobalConfigToProto() { }

	protected virtual GlobalConfig ToProto(GlobalConfigDefinition globalConfig) { }

}

