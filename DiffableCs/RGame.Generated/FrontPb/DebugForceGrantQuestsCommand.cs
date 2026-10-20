namespace FrontPb;

public sealed class DebugForceGrantQuestsCommand : IMessage<DebugForceGrantQuestsCommand>, IMessage, IEquatable<DebugForceGrantQuestsCommand>, IDeepCloneable<DebugForceGrantQuestsCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceGrantQuestsCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugForceGrantQuestsCommand> _parser; //Field offset: 0x0
	public const int ForceDailyGrantQuestsCountFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int forceDailyGrantQuestsCount_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ForceDailyGrantQuestsCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceGrantQuestsCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugForceGrantQuestsCommand() { }

	[DebuggerNonUserCode]
	public DebugForceGrantQuestsCommand() { }

	[DebuggerNonUserCode]
	public DebugForceGrantQuestsCommand(DebugForceGrantQuestsCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceGrantQuestsCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceGrantQuestsCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ForceDailyGrantQuestsCount() { }

	public static MessageParser<DebugForceGrantQuestsCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceGrantQuestsCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ForceDailyGrantQuestsCount(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

