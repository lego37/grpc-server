namespace FrontPb;

public sealed class DebugGameInstanceListNotification : IMessage<DebugGameInstanceListNotification>, IMessage, IEquatable<DebugGameInstanceListNotification>, IDeepCloneable<DebugGameInstanceListNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugGameInstanceListNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugGameInstanceListNotification> _parser; //Field offset: 0x0
	public const int InstancesFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<GameConnectionInfo> _repeated_instances_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<GameConnectionInfo> instances_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<GameConnectionInfo> Instances
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugGameInstanceListNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugGameInstanceListNotification() { }

	[DebuggerNonUserCode]
	public DebugGameInstanceListNotification() { }

	[DebuggerNonUserCode]
	public DebugGameInstanceListNotification(DebugGameInstanceListNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugGameInstanceListNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugGameInstanceListNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<GameConnectionInfo> get_Instances() { }

	public static MessageParser<DebugGameInstanceListNotification> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugGameInstanceListNotification other) { }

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

