namespace CommonPb;

public sealed class SeasonConfig : IMessage<SeasonConfig>, IMessage, IEquatable<SeasonConfig>, IDeepCloneable<SeasonConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SeasonConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SeasonConfig> _parser; //Field offset: 0x0
	public const int SeasonIdFieldNumber = 1; //Field offset: 0x0
	public const int BattlePassFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint seasonId_; //Field offset: 0x18
	private BattlePassConfig battlePass_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public BattlePassConfig BattlePass
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SeasonConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint SeasonId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static SeasonConfig() { }

	[DebuggerNonUserCode]
	public SeasonConfig() { }

	[DebuggerNonUserCode]
	public SeasonConfig(SeasonConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SeasonConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SeasonConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BattlePassConfig get_BattlePass() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SeasonConfig> get_Parser() { }

	public uint get_SeasonId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SeasonConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BattlePass(BattlePassConfig value) { }

	public void set_SeasonId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

