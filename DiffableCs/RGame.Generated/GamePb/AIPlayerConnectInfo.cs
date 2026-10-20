namespace GamePb;

public sealed class AIPlayerConnectInfo : IMessage<AIPlayerConnectInfo>, IMessage, IEquatable<AIPlayerConnectInfo>, IDeepCloneable<AIPlayerConnectInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIPlayerConnectInfo <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AIPlayerConnectInfo> _parser; //Field offset: 0x0
	public const int HostClientPlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int SequenceIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerGameHandle hostClientPlayerHandle_; //Field offset: 0x18
	private uint sequenceId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public PlayerGameHandle HostClientPlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIPlayerConnectInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint SequenceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static AIPlayerConnectInfo() { }

	[DebuggerNonUserCode]
	public AIPlayerConnectInfo() { }

	[DebuggerNonUserCode]
	public AIPlayerConnectInfo(AIPlayerConnectInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIPlayerConnectInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIPlayerConnectInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public PlayerGameHandle get_HostClientPlayerHandle() { }

	public static MessageParser<AIPlayerConnectInfo> get_Parser() { }

	public uint get_SequenceId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIPlayerConnectInfo other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_HostClientPlayerHandle(PlayerGameHandle value) { }

	public void set_SequenceId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

