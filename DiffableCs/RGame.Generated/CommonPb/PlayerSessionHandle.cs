namespace CommonPb;

public sealed class PlayerSessionHandle : IMessage<PlayerSessionHandle>, IMessage, IEquatable<PlayerSessionHandle>, IDeepCloneable<PlayerSessionHandle>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerSessionHandle <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<PlayerSessionHandle> _parser; //Field offset: 0x0
	public const int SessionIdFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string sessionId_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerSessionHandle> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SessionId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static PlayerSessionHandle() { }

	[DebuggerNonUserCode]
	public PlayerSessionHandle() { }

	[DebuggerNonUserCode]
	public PlayerSessionHandle(PlayerSessionHandle other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerSessionHandle Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerSessionHandle other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerSessionHandle> get_Parser() { }

	public string get_SessionId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerSessionHandle other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SessionId(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

