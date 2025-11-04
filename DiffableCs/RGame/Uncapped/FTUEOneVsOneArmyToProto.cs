namespace Uncapped;

public class FTUEOneVsOneArmyToProto : OverrideToProto<ArmySetup, ArmyConfig>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IntKey`1<UnitType>, Boolean> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateDynamicConfig>b__7_0(IntKey<UnitType> unit) { }

	}

	protected ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x18
	public Deck Deck; //Field offset: 0x20
	public LocalizedString AIName; //Field offset: 0x28
	public Cosmetics EnemyCosmetics; //Field offset: 0x30
	public Deck EnemyDeck; //Field offset: 0x38
	public IntKey<AIProfile> EnemyAIProfile; //Field offset: 0x40

	public FTUEOneVsOneArmyToProto() { }

	public virtual void Inject(ClientGlobalConfigDefinition clientGlobalConfig) { }

	public virtual void UpdateDynamicConfig(DynamicGameConfig gameConfig, FrontServerIntegration frontServerIntegration, Cosmetics playerCosmetics) { }

}

