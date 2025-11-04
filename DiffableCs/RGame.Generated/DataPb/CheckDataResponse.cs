namespace DataPb;

public sealed class CheckDataResponse : IMessage<CheckDataResponse>, IMessage, IEquatable<CheckDataResponse>, IDeepCloneable<CheckDataResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CheckDataResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<CheckDataResponse> _parser; //Field offset: 0x0
	public const int DataVersionResponseFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private VersionResponse dataVersionResponse_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public VersionResponse DataVersionResponse
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<CheckDataResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static CheckDataResponse() { }

	[DebuggerNonUserCode]
	public CheckDataResponse() { }

	[DebuggerNonUserCode]
	public CheckDataResponse(CheckDataResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CheckDataResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(CheckDataResponse other) { }

	public VersionResponse get_DataVersionResponse() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<CheckDataResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CheckDataResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DataVersionResponse(VersionResponse value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

