namespace CommonPb;

public sealed class DebugResetFulfilledTwitchDropsCommand : IMessage<DebugResetFulfilledTwitchDropsCommand>, IMessage, IEquatable<DebugResetFulfilledTwitchDropsCommand>, IDeepCloneable<DebugResetFulfilledTwitchDropsCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugResetFulfilledTwitchDropsCommand <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DebugResetFulfilledTwitchDropsCommand> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int LinkedTwitchAccountIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private string linkedTwitchAccountId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public string LinkedTwitchAccountId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugResetFulfilledTwitchDropsCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static DebugResetFulfilledTwitchDropsCommand() { }

	[DebuggerNonUserCode]
	public DebugResetFulfilledTwitchDropsCommand() { }

	[DebuggerNonUserCode]
	public DebugResetFulfilledTwitchDropsCommand(DebugResetFulfilledTwitchDropsCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugResetFulfilledTwitchDropsCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugResetFulfilledTwitchDropsCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_LinkedTwitchAccountId() { }

	public static MessageParser<DebugResetFulfilledTwitchDropsCommand> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugResetFulfilledTwitchDropsCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_LinkedTwitchAccountId(string value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

