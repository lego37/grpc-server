namespace FrontPb;

public sealed class DebugForceABPostPGLosingBotGroupCommand : IMessage<DebugForceABPostPGLosingBotGroupCommand>, IMessage, IEquatable<DebugForceABPostPGLosingBotGroupCommand>, IDeepCloneable<DebugForceABPostPGLosingBotGroupCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceABPostPGLosingBotGroupCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugForceABPostPGLosingBotGroupCommand> _parser; //Field offset: 0x0
	public const int GroupFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long group_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long Group
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceABPostPGLosingBotGroupCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugForceABPostPGLosingBotGroupCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABPostPGLosingBotGroupCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABPostPGLosingBotGroupCommand(DebugForceABPostPGLosingBotGroupCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceABPostPGLosingBotGroupCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceABPostPGLosingBotGroupCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_Group() { }

	public static MessageParser<DebugForceABPostPGLosingBotGroupCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceABPostPGLosingBotGroupCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Group(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

