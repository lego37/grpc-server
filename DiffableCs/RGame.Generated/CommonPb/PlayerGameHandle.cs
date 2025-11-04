namespace CommonPb;

public sealed class PlayerGameHandle : IMessage<PlayerGameHandle>, IMessage, IEquatable<PlayerGameHandle>, IDeepCloneable<PlayerGameHandle>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerGameHandle <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PlayerGameHandle> _parser; //Field offset: 0x0
	public const int PlayerHandleWithNameFieldNumber = 1; //Field offset: 0x0
	public const int AiProfileIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandleWithName_; //Field offset: 0x18
	private uint aiProfileId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public uint AiProfileId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerGameHandle> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName PlayerHandleWithName
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PlayerGameHandle() { }

	[DebuggerNonUserCode]
	public PlayerGameHandle() { }

	[DebuggerNonUserCode]
	public PlayerGameHandle(PlayerGameHandle other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerGameHandle Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerGameHandle other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_AiProfileId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerGameHandle> get_Parser() { }

	public PlayerHandleWithName get_PlayerHandleWithName() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerGameHandle other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiProfileId(uint value) { }

	public void set_PlayerHandleWithName(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

