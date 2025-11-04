namespace CommonPb;

public sealed class ProvingGroundsManagementConfig : IMessage<ProvingGroundsManagementConfig>, IMessage, IEquatable<ProvingGroundsManagementConfig>, IDeepCloneable<ProvingGroundsManagementConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProvingGroundsManagementConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ProvingGroundsManagementConfig> _parser; //Field offset: 0x0
	public const int AbGroupsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABTestingGroupProvingGrounds> _repeated_abGroups_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ABTestingGroupProvingGrounds> abGroups_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public RepeatedField<ABTestingGroupProvingGrounds> AbGroups
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProvingGroundsManagementConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ProvingGroundsManagementConfig() { }

	[DebuggerNonUserCode]
	public ProvingGroundsManagementConfig() { }

	[DebuggerNonUserCode]
	public ProvingGroundsManagementConfig(ProvingGroundsManagementConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProvingGroundsManagementConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ProvingGroundsManagementConfig other) { }

	public RepeatedField<ABTestingGroupProvingGrounds> get_AbGroups() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ProvingGroundsManagementConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProvingGroundsManagementConfig other) { }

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

