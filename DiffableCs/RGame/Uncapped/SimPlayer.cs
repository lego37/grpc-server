namespace Uncapped;

public class SimPlayer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DeckEntitlements, IEnumerable`1<IntKey`1<CosmeticItem>>> <>9__21_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<IntKey`1<CosmeticItem>> <Init>b__21_0(DeckEntitlements x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public Nullable<Entitlement> entitlement; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal IntKey<CosmeticItem> <Init>b__1(int i) { }

	}

	public SimPlayerHandle Handle; //Field offset: 0x10
	public uint ArmyID; //Field offset: 0x38
	public uint AllianceID; //Field offset: 0x3C
	public SimDeck Deck; //Field offset: 0x40
	protected CadenceHandle _pingCadence; //Field offset: 0x48
	protected CadenceHandle _pingAdditionalCadence; //Field offset: 0x58
	protected CadenceHandle _sprayCadence; //Field offset: 0x68
	protected CadenceHandle _emoteCadence; //Field offset: 0x78
	public Cosmetics Cosmetics; //Field offset: 0x88
	public IntKey<CosmeticItem> Portrait; //Field offset: 0x90
	public IntKey<CosmeticItem> Banner; //Field offset: 0x94
	public int Rating; //Field offset: 0x98
	public MatchmakingLeague League; //Field offset: 0x9C

	public string AliasAwareName
	{
		 get { } //Length: 5
	}

	public SimPlayer() { }

	public string get_AliasAwareName() { }

	private CadenceHandle GetPingCadence(CadenceType cadenceType) { }

	public void Init(JoinedPlayer newlyJoined, CadenceManager cadenceManager, StaticGameData staticGameData, ClientGlobalConfigDefinition clientConfig, ServiceManager serviceManager) { }

	public bool IsEmoteReady() { }

	public bool IsPingReady(IntKey<PingType> pingType) { }

	public bool IsSprayReady() { }

	public void Release() { }

	public bool RequestEmote() { }

	public bool RequestPing(IntKey<PingType> pingType) { }

	public bool RequestSpray() { }

	public virtual string ToString() { }

}

