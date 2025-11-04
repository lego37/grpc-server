namespace AccountPb;

public sealed class SteamIdBlockRequest : IMessage<SteamIdBlockRequest>, IMessage, IEquatable<SteamIdBlockRequest>, IDeepCloneable<SteamIdBlockRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamIdBlockRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SteamIdBlockRequest> _parser; //Field offset: 0x0
	public const int AppIdFieldNumber = 1; //Field offset: 0x0
	public const int BlockSizeFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string appId_; //Field offset: 0x18
	private ulong blockSize_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public string AppId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public ulong BlockSize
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
	public static MessageParser<SteamIdBlockRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static SteamIdBlockRequest() { }

	[DebuggerNonUserCode]
	public SteamIdBlockRequest() { }

	[DebuggerNonUserCode]
	public SteamIdBlockRequest(SteamIdBlockRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamIdBlockRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamIdBlockRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_AppId() { }

	public ulong get_BlockSize() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SteamIdBlockRequest> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamIdBlockRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AppId(string value) { }

	public void set_BlockSize(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

