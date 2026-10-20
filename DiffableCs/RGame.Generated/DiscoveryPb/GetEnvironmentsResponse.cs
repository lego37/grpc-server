namespace DiscoveryPb;

public sealed class GetEnvironmentsResponse : IMessage<GetEnvironmentsResponse>, IMessage, IEquatable<GetEnvironmentsResponse>, IDeepCloneable<GetEnvironmentsResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetEnvironmentsResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<GetEnvironmentsResponse> _parser; //Field offset: 0x0
	public const int EnvironmentsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<EnvironmentConfig> _repeated_environments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<EnvironmentConfig> environments_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<EnvironmentConfig> Environments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetEnvironmentsResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GetEnvironmentsResponse() { }

	[DebuggerNonUserCode]
	public GetEnvironmentsResponse() { }

	[DebuggerNonUserCode]
	public GetEnvironmentsResponse(GetEnvironmentsResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetEnvironmentsResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GetEnvironmentsResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<EnvironmentConfig> get_Environments() { }

	public static MessageParser<GetEnvironmentsResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetEnvironmentsResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

