namespace GamePb;

public sealed class SuddenDeathRules : IMessage<SuddenDeathRules>, IMessage, IEquatable<SuddenDeathRules>, IDeepCloneable<SuddenDeathRules>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SuddenDeathRules <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SuddenDeathRules> _parser; //Field offset: 0x0
	public const int BalanceOfPowerThresholdFieldNumber = 1; //Field offset: 0x0
	public const int TimeUntilDeadFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long balanceOfPowerThreshold_; //Field offset: 0x18
	private long timeUntilDead_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public long BalanceOfPowerThreshold
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SuddenDeathRules> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long TimeUntilDead
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static SuddenDeathRules() { }

	[DebuggerNonUserCode]
	public SuddenDeathRules() { }

	[DebuggerNonUserCode]
	public SuddenDeathRules(SuddenDeathRules other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SuddenDeathRules Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SuddenDeathRules other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public long get_BalanceOfPowerThreshold() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SuddenDeathRules> get_Parser() { }

	public long get_TimeUntilDead() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SuddenDeathRules other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BalanceOfPowerThreshold(long value) { }

	public void set_TimeUntilDead(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

