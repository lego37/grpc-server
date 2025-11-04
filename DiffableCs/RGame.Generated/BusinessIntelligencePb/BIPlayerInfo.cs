namespace BusinessIntelligencePb;

public sealed class BIPlayerInfo : IMessage<BIPlayerInfo>, IMessage, IEquatable<BIPlayerInfo>, IDeepCloneable<BIPlayerInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BIPlayerInfo <.cctor>b__117_0() { }

	}

	private static readonly MessageParser<BIPlayerInfo> _parser; //Field offset: 0x0
	public const int SDeckHashFieldNumber = 18; //Field offset: 0x0
	public const int IAiFillReasonFieldNumber = 17; //Field offset: 0x0
	public const int JPlayerGameStatsFieldNumber = 16; //Field offset: 0x0
	public const int IPracticeVsAiInitFieldNumber = 15; //Field offset: 0x0
	public const int BFinishedGameFieldNumber = 14; //Field offset: 0x0
	public const int JPlayerMmrInfoFieldNumber = 13; //Field offset: 0x0
	public const int ACosmeticsFieldNumber = 12; //Field offset: 0x0
	public const int ADeckFieldNumber = 11; //Field offset: 0x0
	public const int JPlayerCheatModifiersFieldNumber = 19; //Field offset: 0x0
	public const int BInGroupFieldNumber = 9; //Field offset: 0x0
	public const int BInPgFieldNumber = 8; //Field offset: 0x0
	public const int BInFtueFieldNumber = 7; //Field offset: 0x0
	public const int IAiProfileIdFieldNumber = 10; //Field offset: 0x0
	public const int BIsAiFieldNumber = 6; //Field offset: 0x0
	public const int NFeatureFlagsFieldNumber = 1; //Field offset: 0x0
	public const int IArmyIdFieldNumber = 3; //Field offset: 0x0
	public const int IAllianceIdFieldNumber = 2; //Field offset: 0x0
	public const int IGroupIdFieldNumber = 5; //Field offset: 0x0
	public const int IPlacementFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_aDeck_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt32> _repeated_aCosmetics_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong nFeatureFlags_; //Field offset: 0x18
	private uint iAllianceId_; //Field offset: 0x20
	private uint iArmyId_; //Field offset: 0x24
	private uint iPlacement_; //Field offset: 0x28
	private uint iGroupId_; //Field offset: 0x2C
	private bool bIsAi_; //Field offset: 0x30
	private bool bInFtue_; //Field offset: 0x31
	private bool bInPg_; //Field offset: 0x32
	private bool bInGroup_; //Field offset: 0x33
	private int iAiProfileId_; //Field offset: 0x34
	private readonly RepeatedField<UInt32> aDeck_; //Field offset: 0x38
	private readonly RepeatedField<UInt32> aCosmetics_; //Field offset: 0x40
	private BIPlayerMMRInfo jPlayerMmrInfo_; //Field offset: 0x48
	private bool bFinishedGame_; //Field offset: 0x50
	private PracticeVsAIInitiation iPracticeVsAiInit_; //Field offset: 0x54
	private BIPlayerGameStatistics jPlayerGameStats_; //Field offset: 0x58
	private int iAiFillReason_; //Field offset: 0x60
	private string sDeckHash_; //Field offset: 0x68
	private BIPlayerCheatModifiers jPlayerCheatModifiers_; //Field offset: 0x70

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ACosmetics
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ADeck
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool BFinishedGame
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BInFtue
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BInGroup
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BInPg
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BIsAi
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int IAiFillReason
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IAiProfileId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IAllianceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IArmyId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IGroupId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IPlacement
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PracticeVsAIInitiation IPracticeVsAiInit
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public BIPlayerCheatModifiers JPlayerCheatModifiers
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public BIPlayerGameStatistics JPlayerGameStats
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public BIPlayerMMRInfo JPlayerMmrInfo
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ulong NFeatureFlags
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<BIPlayerInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SDeckHash
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static BIPlayerInfo() { }

	[DebuggerNonUserCode]
	public BIPlayerInfo() { }

	[DebuggerNonUserCode]
	public BIPlayerInfo(BIPlayerInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BIPlayerInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BIPlayerInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_ACosmetics() { }

	public RepeatedField<UInt32> get_ADeck() { }

	public bool get_BFinishedGame() { }

	public bool get_BInFtue() { }

	public bool get_BInGroup() { }

	public bool get_BInPg() { }

	public bool get_BIsAi() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_IAiFillReason() { }

	public int get_IAiProfileId() { }

	public uint get_IAllianceId() { }

	public uint get_IArmyId() { }

	public uint get_IGroupId() { }

	public uint get_IPlacement() { }

	public PracticeVsAIInitiation get_IPracticeVsAiInit() { }

	public BIPlayerCheatModifiers get_JPlayerCheatModifiers() { }

	public BIPlayerGameStatistics get_JPlayerGameStats() { }

	public BIPlayerMMRInfo get_JPlayerMmrInfo() { }

	public ulong get_NFeatureFlags() { }

	public static MessageParser<BIPlayerInfo> get_Parser() { }

	public string get_SDeckHash() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BIPlayerInfo other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BFinishedGame(bool value) { }

	public void set_BInFtue(bool value) { }

	public void set_BInGroup(bool value) { }

	public void set_BInPg(bool value) { }

	public void set_BIsAi(bool value) { }

	public void set_IAiFillReason(int value) { }

	public void set_IAiProfileId(int value) { }

	public void set_IAllianceId(uint value) { }

	public void set_IArmyId(uint value) { }

	public void set_IGroupId(uint value) { }

	public void set_IPlacement(uint value) { }

	public void set_IPracticeVsAiInit(PracticeVsAIInitiation value) { }

	public void set_JPlayerCheatModifiers(BIPlayerCheatModifiers value) { }

	public void set_JPlayerGameStats(BIPlayerGameStatistics value) { }

	public void set_JPlayerMmrInfo(BIPlayerMMRInfo value) { }

	public void set_NFeatureFlags(ulong value) { }

	public void set_SDeckHash(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

