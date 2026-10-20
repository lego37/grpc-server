namespace FrontPb;

public sealed class GetFilteredEnvironmentsResponse : IMessage<GetFilteredEnvironmentsResponse>, IMessage, IEquatable<GetFilteredEnvironmentsResponse>, IDeepCloneable<GetFilteredEnvironmentsResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetFilteredEnvironmentsResponse <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<GetFilteredEnvironmentsResponse> _parser; //Field offset: 0x0
	public const int AccessibleEnvironmentsFieldNumber = 1; //Field offset: 0x0
	public const int InaccessibleEnvironmentsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<EnvironmentConfig> _repeated_accessibleEnvironments_codec; //Field offset: 0x8
	private static readonly FieldCodec<EnvironmentConfig> _repeated_inaccessibleEnvironments_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<EnvironmentConfig> accessibleEnvironments_; //Field offset: 0x18
	private readonly RepeatedField<EnvironmentConfig> inaccessibleEnvironments_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<EnvironmentConfig> AccessibleEnvironments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<EnvironmentConfig> InaccessibleEnvironments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetFilteredEnvironmentsResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GetFilteredEnvironmentsResponse() { }

	[DebuggerNonUserCode]
	public GetFilteredEnvironmentsResponse() { }

	[DebuggerNonUserCode]
	public GetFilteredEnvironmentsResponse(GetFilteredEnvironmentsResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetFilteredEnvironmentsResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GetFilteredEnvironmentsResponse other) { }

	public RepeatedField<EnvironmentConfig> get_AccessibleEnvironments() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<EnvironmentConfig> get_InaccessibleEnvironments() { }

	public static MessageParser<GetFilteredEnvironmentsResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetFilteredEnvironmentsResponse other) { }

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

