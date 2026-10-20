namespace FrontPb;

public sealed class DebugForceABPostGradLosingBotGroupCommand : IMessage<DebugForceABPostGradLosingBotGroupCommand>, IMessage, IEquatable<DebugForceABPostGradLosingBotGroupCommand>, IDeepCloneable<DebugForceABPostGradLosingBotGroupCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceABPostGradLosingBotGroupCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugForceABPostGradLosingBotGroupCommand> _parser; //Field offset: 0x0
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
	public static MessageParser<DebugForceABPostGradLosingBotGroupCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugForceABPostGradLosingBotGroupCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABPostGradLosingBotGroupCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABPostGradLosingBotGroupCommand(DebugForceABPostGradLosingBotGroupCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceABPostGradLosingBotGroupCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceABPostGradLosingBotGroupCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_Group() { }

	public static MessageParser<DebugForceABPostGradLosingBotGroupCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceABPostGradLosingBotGroupCommand other) { }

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

