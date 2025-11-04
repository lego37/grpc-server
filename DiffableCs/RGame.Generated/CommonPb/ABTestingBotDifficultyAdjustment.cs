namespace CommonPb;

public sealed class ABTestingBotDifficultyAdjustment : IMessage<ABTestingBotDifficultyAdjustment>, IMessage, IEquatable<ABTestingBotDifficultyAdjustment>, IDeepCloneable<ABTestingBotDifficultyAdjustment>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABTestingBotDifficultyAdjustment <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<ABTestingBotDifficultyAdjustment> _parser; //Field offset: 0x0
	public const int WinThresholdFieldNumber = 1; //Field offset: 0x0
	public const int NumConsecutiveWinsFieldNumber = 2; //Field offset: 0x0
	public const int WinAdjustmentValueFieldNumber = 3; //Field offset: 0x0
	public const int NumConsecutiveLossesFieldNumber = 4; //Field offset: 0x0
	public const int LossAdjustmentValueFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int winThreshold_; //Field offset: 0x18
	private uint numConsecutiveWins_; //Field offset: 0x1C
	private int winAdjustmentValue_; //Field offset: 0x20
	private uint numConsecutiveLosses_; //Field offset: 0x24
	private int lossAdjustmentValue_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int LossAdjustmentValue
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint NumConsecutiveLosses
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint NumConsecutiveWins
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABTestingBotDifficultyAdjustment> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public int WinAdjustmentValue
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int WinThreshold
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static ABTestingBotDifficultyAdjustment() { }

	[DebuggerNonUserCode]
	public ABTestingBotDifficultyAdjustment() { }

	[DebuggerNonUserCode]
	public ABTestingBotDifficultyAdjustment(ABTestingBotDifficultyAdjustment other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABTestingBotDifficultyAdjustment Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ABTestingBotDifficultyAdjustment other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_LossAdjustmentValue() { }

	public uint get_NumConsecutiveLosses() { }

	public uint get_NumConsecutiveWins() { }

	public static MessageParser<ABTestingBotDifficultyAdjustment> get_Parser() { }

	public int get_WinAdjustmentValue() { }

	public int get_WinThreshold() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABTestingBotDifficultyAdjustment other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_LossAdjustmentValue(int value) { }

	public void set_NumConsecutiveLosses(uint value) { }

	public void set_NumConsecutiveWins(uint value) { }

	public void set_WinAdjustmentValue(int value) { }

	public void set_WinThreshold(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

