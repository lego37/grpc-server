namespace Uncapped;

public class FTUEArmyToProto : OverrideToProto<ArmySetup, ArmyConfig>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IntKey`1<UnitType>, Boolean> <>9__7_0; //Field offset: 0x8
		public static Func<IntKey`1<UnitType>, Boolean> <>9__7_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateDynamicConfig>b__7_0(IntKey<UnitType> unit) { }

		internal bool <UpdateDynamicConfig>b__7_1(IntKey<UnitType> unit) { }

	}

	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x18
	public Deck PlayerDeck; //Field offset: 0x20
	public Cosmetics PlayerCosmetics; //Field offset: 0x28
	public LocalizedString EnemyPlayerName; //Field offset: 0x30
	public Deck EnemyDeck; //Field offset: 0x38
	public Cosmetics EnemyCosmetics; //Field offset: 0x40

	public FTUEArmyToProto() { }

	public virtual void Inject(ClientGlobalConfigDefinition clientGlobalConfig) { }

	protected virtual ArmyConfig ToProto(ArmySetup armySetup) { }

	public virtual void UpdateDynamicConfig(DynamicGameConfig gameConfig, FrontServerIntegration frontServerIntegration, Cosmetics cosmetics) { }

}

