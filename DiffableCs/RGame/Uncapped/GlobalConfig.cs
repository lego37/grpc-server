namespace Uncapped;

public class GlobalConfig
{
	public int GameLength; //Field offset: 0x10
	public int PregameCountdownLength; //Field offset: 0x14
	public int BalanceOfPowerLength; //Field offset: 0x18
	public IntKey<UnitType> HQUnitType; //Field offset: 0x1C
	public IntKey<UnitType> ExpansionBuiltUnitType; //Field offset: 0x20
	public IntKey<UnitType> ExpansionDormantEntityType; //Field offset: 0x24
	public IntKey<UnitType> WorkerEntityType; //Field offset: 0x28
	public LabelFilter IncludeInSelectAllArmy; //Field offset: 0x30
	public LabelFilter ImmobileFilter; //Field offset: 0x38
	public LabelFilter FlyingFilter; //Field offset: 0x40
	public DeckConfiguration DeckConfiguration; //Field offset: 0x48
	public CadenceRules PingCadenceRules; //Field offset: 0x50
	public CadenceRules PingAdditionalCadenceRules; //Field offset: 0x58
	public CadenceRules SprayCadenceRules; //Field offset: 0x60
	public CadenceRules EmoteCadenceRules; //Field offset: 0x68
	public int MaxQueuedCommands; //Field offset: 0x70
	public float ActivationTime; //Field offset: 0x74
	public int SupplyCapacity; //Field offset: 0x78
	public bool HideGameClock; //Field offset: 0x7C
	public bool IsFtueMode; //Field offset: 0x7D
	public bool AIAutoJoin; //Field offset: 0x7E
	public bool ShowDynamicTutorial; //Field offset: 0x7F
	public bool AllowDualResearch; //Field offset: 0x80

	public GlobalConfig() { }

	public GlobalConfig(GlobalConfig globalConfig) { }

	public void FromProto(GlobalConfig globalConfig) { }

}

