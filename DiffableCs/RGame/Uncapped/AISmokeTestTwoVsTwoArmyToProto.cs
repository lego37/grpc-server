namespace Uncapped;

public class AISmokeTestTwoVsTwoArmyToProto : OverrideToProto<ArmySetup, ArmyConfig>
{
	protected ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x18
	public Deck[] Deck; //Field offset: 0x20
	public IntKey<AIProfile>[] AIProfile; //Field offset: 0x28

	public AISmokeTestTwoVsTwoArmyToProto() { }

	public virtual void Inject(ClientGlobalConfigDefinition clientGlobalConfig) { }

	public virtual void UpdateDynamicConfig(DynamicGameConfig gameConfig, FrontServerIntegration frontServerIntegration, Cosmetics cosmetics) { }

}

