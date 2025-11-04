namespace CommonPb;

public sealed class ServiceGeneralSettingsConfig : IMessage<ServiceGeneralSettingsConfig>, IMessage, IEquatable<ServiceGeneralSettingsConfig>, IDeepCloneable<ServiceGeneralSettingsConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServiceGeneralSettingsConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ServiceGeneralSettingsConfig> _parser; //Field offset: 0x0
	public const int ServiceEventTimeOffsetSecondsFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long serviceEventTimeOffsetSeconds_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ServiceGeneralSettingsConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long ServiceEventTimeOffsetSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static ServiceGeneralSettingsConfig() { }

	[DebuggerNonUserCode]
	public ServiceGeneralSettingsConfig() { }

	[DebuggerNonUserCode]
	public ServiceGeneralSettingsConfig(ServiceGeneralSettingsConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ServiceGeneralSettingsConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ServiceGeneralSettingsConfig other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ServiceGeneralSettingsConfig> get_Parser() { }

	public long get_ServiceEventTimeOffsetSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ServiceGeneralSettingsConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ServiceEventTimeOffsetSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

