namespace AccountPb;

public sealed class SteamIdBlockResponse : IMessage<SteamIdBlockResponse>, IMessage, IEquatable<SteamIdBlockResponse>, IDeepCloneable<SteamIdBlockResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamIdBlockResponse <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SteamIdBlockResponse> _parser; //Field offset: 0x0
	public const int BlockStartFieldNumber = 1; //Field offset: 0x0
	public const int BlockEndFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong blockStart_; //Field offset: 0x18
	private ulong blockEnd_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public ulong BlockEnd
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong BlockStart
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
	public static MessageParser<SteamIdBlockResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static SteamIdBlockResponse() { }

	[DebuggerNonUserCode]
	public SteamIdBlockResponse() { }

	[DebuggerNonUserCode]
	public SteamIdBlockResponse(SteamIdBlockResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamIdBlockResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamIdBlockResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ulong get_BlockEnd() { }

	public ulong get_BlockStart() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SteamIdBlockResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamIdBlockResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BlockEnd(ulong value) { }

	public void set_BlockStart(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

