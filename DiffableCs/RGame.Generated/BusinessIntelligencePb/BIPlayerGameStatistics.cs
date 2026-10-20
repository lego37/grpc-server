namespace BusinessIntelligencePb;

public sealed class BIPlayerGameStatistics : IMessage<BIPlayerGameStatistics>, IMessage, IEquatable<BIPlayerGameStatistics>, IDeepCloneable<BIPlayerGameStatistics>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BIPlayerGameStatistics <.cctor>b__187_0() { }

	}

	private static readonly MessageParser<BIPlayerGameStatistics> _parser; //Field offset: 0x0
	public const int AExpansionDestroyedTimesFieldNumber = 14; //Field offset: 0x0
	public const int NWorkersKilledFieldNumber = 15; //Field offset: 0x0
	public const int JUiActionsFieldNumber = 33; //Field offset: 0x0
	public const int NUnitsBuiltFieldNumber = 17; //Field offset: 0x0
	public const int NUnitsKilledFieldNumber = 18; //Field offset: 0x0
	public const int NUnitsLostFieldNumber = 19; //Field offset: 0x0
	public const int TsFoundryFieldNumber = 20; //Field offset: 0x0
	public const int TsStarforgeFieldNumber = 21; //Field offset: 0x0
	public const int TsAdvFoundryFieldNumber = 22; //Field offset: 0x0
	public const int TsAdvStarforgeFieldNumber = 23; //Field offset: 0x0
	public const int IApmFieldNumber = 24; //Field offset: 0x0
	public const int IEapmFieldNumber = 25; //Field offset: 0x0
	public const int IRttMsFieldNumber = 26; //Field offset: 0x0
	public const int IFpsFieldNumber = 27; //Field offset: 0x0
	public const int BConcedeFieldNumber = 28; //Field offset: 0x0
	public const int JUnitsBuiltFieldNumber = 29; //Field offset: 0x0
	public const int JUnitsKilledFieldNumber = 30; //Field offset: 0x0
	public const int JUnitsLostFieldNumber = 31; //Field offset: 0x0
	public const int JAbilityUseFieldNumber = 32; //Field offset: 0x0
	public const int AExpansionCreatedTimesFieldNumber = 13; //Field offset: 0x0
	public const int NExpansionsLostFieldNumber = 12; //Field offset: 0x0
	public const int NWorkersLostFieldNumber = 16; //Field offset: 0x0
	public const int NExpansionsDestroyedFieldNumber = 11; //Field offset: 0x0
	public const int NBlueResourceGatheredFieldNumber = 4; //Field offset: 0x0
	public const int NRedResourceEndFieldNumber = 3; //Field offset: 0x0
	public const int NHighestTeamArmySupplyFieldNumber = 8; //Field offset: 0x0
	public const int NBlueResourceSpentFieldNumber = 5; //Field offset: 0x0
	public const int NRedResourceSpentFieldNumber = 2; //Field offset: 0x0
	public const int NArmySupplyEndFieldNumber = 9; //Field offset: 0x0
	public const int NHighestArmySupplyFieldNumber = 7; //Field offset: 0x0
	public const int NRedResourceGatheredFieldNumber = 1; //Field offset: 0x0
	public const int NExpansionsBuiltFieldNumber = 10; //Field offset: 0x0
	public const int NBlueResourceEndFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<UInt64> _repeated_aExpansionCreatedTimes_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt64> _repeated_aExpansionDestroyedTimes_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong nRedResourceGathered_; //Field offset: 0x18
	private ulong nRedResourceSpent_; //Field offset: 0x20
	private ulong nRedResourceEnd_; //Field offset: 0x28
	private ulong nBlueResourceGathered_; //Field offset: 0x30
	private ulong nBlueResourceSpent_; //Field offset: 0x38
	private ulong nBlueResourceEnd_; //Field offset: 0x40
	private ulong nHighestArmySupply_; //Field offset: 0x48
	private ulong nHighestTeamArmySupply_; //Field offset: 0x50
	private ulong nArmySupplyEnd_; //Field offset: 0x58
	private ulong nExpansionsBuilt_; //Field offset: 0x60
	private ulong nExpansionsDestroyed_; //Field offset: 0x68
	private ulong nExpansionsLost_; //Field offset: 0x70
	private readonly RepeatedField<UInt64> aExpansionCreatedTimes_; //Field offset: 0x78
	private readonly RepeatedField<UInt64> aExpansionDestroyedTimes_; //Field offset: 0x80
	private ulong nWorkersKilled_; //Field offset: 0x88
	private ulong nWorkersLost_; //Field offset: 0x90
	private ulong nUnitsBuilt_; //Field offset: 0x98
	private ulong nUnitsKilled_; //Field offset: 0xA0
	private ulong nUnitsLost_; //Field offset: 0xA8
	private ulong tsFoundry_; //Field offset: 0xB0
	private ulong tsStarforge_; //Field offset: 0xB8
	private ulong tsAdvFoundry_; //Field offset: 0xC0
	private ulong tsAdvStarforge_; //Field offset: 0xC8
	private uint iApm_; //Field offset: 0xD0
	private uint iEapm_; //Field offset: 0xD4
	private uint iRttMs_; //Field offset: 0xD8
	private uint iFps_; //Field offset: 0xDC
	private bool bConcede_; //Field offset: 0xE0
	private BIGameAnalyticsStats jUnitsBuilt_; //Field offset: 0xE8
	private BIGameAnalyticsStats jUnitsKilled_; //Field offset: 0xF0
	private BIGameAnalyticsStats jUnitsLost_; //Field offset: 0xF8
	private BIGameAnalyticsStats jAbilityUse_; //Field offset: 0x100
	private AnalyticsUIActions jUiActions_; //Field offset: 0x108

	[DebuggerNonUserCode]
	public RepeatedField<UInt64> AExpansionCreatedTimes
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt64> AExpansionDestroyedTimes
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	public bool BConcede
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint IApm
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint IEapm
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint IFps
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint IRttMs
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public BIGameAnalyticsStats JAbilityUse
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public AnalyticsUIActions JUiActions
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public BIGameAnalyticsStats JUnitsBuilt
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public BIGameAnalyticsStats JUnitsKilled
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public BIGameAnalyticsStats JUnitsLost
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ulong NArmySupplyEnd
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NBlueResourceEnd
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NBlueResourceGathered
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NBlueResourceSpent
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NExpansionsBuilt
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NExpansionsDestroyed
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NExpansionsLost
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NHighestArmySupply
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NHighestTeamArmySupply
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NRedResourceEnd
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NRedResourceGathered
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NRedResourceSpent
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NUnitsBuilt
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public ulong NUnitsKilled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public ulong NUnitsLost
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public ulong NWorkersKilled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public ulong NWorkersLost
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public static MessageParser<BIPlayerGameStatistics> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ulong TsAdvFoundry
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public ulong TsAdvStarforge
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public ulong TsFoundry
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public ulong TsStarforge
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static BIPlayerGameStatistics() { }

	[DebuggerNonUserCode]
	public BIPlayerGameStatistics() { }

	[DebuggerNonUserCode]
	public BIPlayerGameStatistics(BIPlayerGameStatistics other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BIPlayerGameStatistics Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(BIPlayerGameStatistics other) { }

	public RepeatedField<UInt64> get_AExpansionCreatedTimes() { }

	public RepeatedField<UInt64> get_AExpansionDestroyedTimes() { }

	public bool get_BConcede() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_IApm() { }

	public uint get_IEapm() { }

	public uint get_IFps() { }

	public uint get_IRttMs() { }

	public BIGameAnalyticsStats get_JAbilityUse() { }

	public AnalyticsUIActions get_JUiActions() { }

	public BIGameAnalyticsStats get_JUnitsBuilt() { }

	public BIGameAnalyticsStats get_JUnitsKilled() { }

	public BIGameAnalyticsStats get_JUnitsLost() { }

	public ulong get_NArmySupplyEnd() { }

	public ulong get_NBlueResourceEnd() { }

	public ulong get_NBlueResourceGathered() { }

	public ulong get_NBlueResourceSpent() { }

	public ulong get_NExpansionsBuilt() { }

	public ulong get_NExpansionsDestroyed() { }

	public ulong get_NExpansionsLost() { }

	public ulong get_NHighestArmySupply() { }

	public ulong get_NHighestTeamArmySupply() { }

	public ulong get_NRedResourceEnd() { }

	public ulong get_NRedResourceGathered() { }

	public ulong get_NRedResourceSpent() { }

	public ulong get_NUnitsBuilt() { }

	public ulong get_NUnitsKilled() { }

	public ulong get_NUnitsLost() { }

	public ulong get_NWorkersKilled() { }

	public ulong get_NWorkersLost() { }

	public static MessageParser<BIPlayerGameStatistics> get_Parser() { }

	public ulong get_TsAdvFoundry() { }

	public ulong get_TsAdvStarforge() { }

	public ulong get_TsFoundry() { }

	public ulong get_TsStarforge() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BIPlayerGameStatistics other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BConcede(bool value) { }

	public void set_IApm(uint value) { }

	public void set_IEapm(uint value) { }

	public void set_IFps(uint value) { }

	public void set_IRttMs(uint value) { }

	public void set_JAbilityUse(BIGameAnalyticsStats value) { }

	public void set_JUiActions(AnalyticsUIActions value) { }

	public void set_JUnitsBuilt(BIGameAnalyticsStats value) { }

	public void set_JUnitsKilled(BIGameAnalyticsStats value) { }

	public void set_JUnitsLost(BIGameAnalyticsStats value) { }

	public void set_NArmySupplyEnd(ulong value) { }

	public void set_NBlueResourceEnd(ulong value) { }

	public void set_NBlueResourceGathered(ulong value) { }

	public void set_NBlueResourceSpent(ulong value) { }

	public void set_NExpansionsBuilt(ulong value) { }

	public void set_NExpansionsDestroyed(ulong value) { }

	public void set_NExpansionsLost(ulong value) { }

	public void set_NHighestArmySupply(ulong value) { }

	public void set_NHighestTeamArmySupply(ulong value) { }

	public void set_NRedResourceEnd(ulong value) { }

	public void set_NRedResourceGathered(ulong value) { }

	public void set_NRedResourceSpent(ulong value) { }

	public void set_NUnitsBuilt(ulong value) { }

	public void set_NUnitsKilled(ulong value) { }

	public void set_NUnitsLost(ulong value) { }

	public void set_NWorkersKilled(ulong value) { }

	public void set_NWorkersLost(ulong value) { }

	public void set_TsAdvFoundry(ulong value) { }

	public void set_TsAdvStarforge(ulong value) { }

	public void set_TsFoundry(ulong value) { }

	public void set_TsStarforge(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

