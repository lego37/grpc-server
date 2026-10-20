namespace BusinessIntelligencePb;

public sealed class BattlepassEventTable : IMessage<BattlepassEventTable>, IMessage, IEquatable<BattlepassEventTable>, IDeepCloneable<BattlepassEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BattlepassEventTable <.cctor>b__72_0() { }

	}

	private static readonly MessageParser<BattlepassEventTable> _parser; //Field offset: 0x0
	public const int NGameXpFieldNumber = 7; //Field offset: 0x0
	public const int APaidRewardIdsFieldNumber = 10; //Field offset: 0x0
	public const int NPreviousXpFieldNumber = 6; //Field offset: 0x0
	public const int IProgressionPaidIdFieldNumber = 5; //Field offset: 0x0
	public const int NCurrentXpFieldNumber = 8; //Field offset: 0x0
	public const int IProgressionFreeIdFieldNumber = 4; //Field offset: 0x0
	public const int STransactionIdFieldNumber = 2; //Field offset: 0x0
	public const int SGameIdFieldNumber = 1; //Field offset: 0x0
	public const int ISeasonIdFieldNumber = 3; //Field offset: 0x0
	public const int AFreeRewardIdsFieldNumber = 9; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_aFreeRewardIds_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt32> _repeated_aPaidRewardIds_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string sGameId_; //Field offset: 0x18
	private string sTransactionId_; //Field offset: 0x20
	private uint iSeasonId_; //Field offset: 0x28
	private uint iProgressionFreeId_; //Field offset: 0x2C
	private uint iProgressionPaidId_; //Field offset: 0x30
	private ulong nPreviousXp_; //Field offset: 0x38
	private ulong nGameXp_; //Field offset: 0x40
	private ulong nCurrentXp_; //Field offset: 0x48
	private readonly RepeatedField<UInt32> aFreeRewardIds_; //Field offset: 0x50
	private readonly RepeatedField<UInt32> aPaidRewardIds_; //Field offset: 0x58

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> AFreeRewardIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> APaidRewardIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint IProgressionFreeId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IProgressionPaidId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ISeasonId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ulong NCurrentXp
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NGameXp
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NPreviousXp
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<BattlepassEventTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SGameId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string STransactionId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static BattlepassEventTable() { }

	[DebuggerNonUserCode]
	public BattlepassEventTable() { }

	[DebuggerNonUserCode]
	public BattlepassEventTable(BattlepassEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BattlepassEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BattlepassEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_AFreeRewardIds() { }

	public RepeatedField<UInt32> get_APaidRewardIds() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_IProgressionFreeId() { }

	public uint get_IProgressionPaidId() { }

	public uint get_ISeasonId() { }

	public ulong get_NCurrentXp() { }

	public ulong get_NGameXp() { }

	public ulong get_NPreviousXp() { }

	public static MessageParser<BattlepassEventTable> get_Parser() { }

	public string get_SGameId() { }

	public string get_STransactionId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BattlepassEventTable other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IProgressionFreeId(uint value) { }

	public void set_IProgressionPaidId(uint value) { }

	public void set_ISeasonId(uint value) { }

	public void set_NCurrentXp(ulong value) { }

	public void set_NGameXp(ulong value) { }

	public void set_NPreviousXp(ulong value) { }

	public void set_SGameId(string value) { }

	public void set_STransactionId(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

