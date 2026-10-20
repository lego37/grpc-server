namespace ExternalPb;

public sealed class DebugCommandRequest : IMessage<DebugCommandRequest>, IMessage, IEquatable<DebugCommandRequest>, IDeepCloneable<DebugCommandRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugCommandRequest <.cctor>b__32_0() { }

	}

	internal enum DebugCommandOneofCase
	{
		None = 0,
		ResetFulfilledTwitchDrops = 10,
	}

	private static readonly MessageParser<DebugCommandRequest> _parser; //Field offset: 0x0
	public const int ResetFulfilledTwitchDropsFieldNumber = 10; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object debugCommand_; //Field offset: 0x18
	private DebugCommandOneofCase debugCommandCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public DebugCommandOneofCase DebugCommandCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugCommandRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public DebugResetFulfilledTwitchDropsCommand ResetFulfilledTwitchDrops
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static DebugCommandRequest() { }

	[DebuggerNonUserCode]
	public DebugCommandRequest() { }

	[DebuggerNonUserCode]
	public DebugCommandRequest(DebugCommandRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearDebugCommand() { }

	[DebuggerNonUserCode]
	public override DebugCommandRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugCommandRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public DebugCommandOneofCase get_DebugCommandCase() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugCommandRequest> get_Parser() { }

	public DebugResetFulfilledTwitchDropsCommand get_ResetFulfilledTwitchDrops() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugCommandRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ResetFulfilledTwitchDrops(DebugResetFulfilledTwitchDropsCommand value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

