namespace FrontPb;

public sealed class ClientCheckVersionResponse : IMessage<ClientCheckVersionResponse>, IMessage, IEquatable<ClientCheckVersionResponse>, IDeepCloneable<ClientCheckVersionResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientCheckVersionResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ClientCheckVersionResponse> _parser; //Field offset: 0x0
	public const int FrontVersionResponseFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private VersionResponse frontVersionResponse_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public VersionResponse FrontVersionResponse
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientCheckVersionResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ClientCheckVersionResponse() { }

	[DebuggerNonUserCode]
	public ClientCheckVersionResponse() { }

	[DebuggerNonUserCode]
	public ClientCheckVersionResponse(ClientCheckVersionResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientCheckVersionResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientCheckVersionResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public VersionResponse get_FrontVersionResponse() { }

	public static MessageParser<ClientCheckVersionResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientCheckVersionResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FrontVersionResponse(VersionResponse value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

