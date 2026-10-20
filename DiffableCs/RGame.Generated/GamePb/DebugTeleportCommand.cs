namespace GamePb;

public sealed class DebugTeleportCommand : IMessage<DebugTeleportCommand>, IMessage, IEquatable<DebugTeleportCommand>, IDeepCloneable<DebugTeleportCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugTeleportCommand <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<DebugTeleportCommand> _parser; //Field offset: 0x0
	public const int XFieldNumber = 1; //Field offset: 0x0
	public const int YFieldNumber = 2; //Field offset: 0x0
	public const int ZFieldNumber = 3; //Field offset: 0x0
	public const int EntityIdsFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_entityIds_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long x_; //Field offset: 0x18
	private long y_; //Field offset: 0x20
	private long z_; //Field offset: 0x28
	private readonly RepeatedField<UInt32> entityIds_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> EntityIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugTeleportCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long X
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long Y
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long Z
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DebugTeleportCommand() { }

	[DebuggerNonUserCode]
	public DebugTeleportCommand() { }

	[DebuggerNonUserCode]
	public DebugTeleportCommand(DebugTeleportCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugTeleportCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugTeleportCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<UInt32> get_EntityIds() { }

	public static MessageParser<DebugTeleportCommand> get_Parser() { }

	public long get_X() { }

	public long get_Y() { }

	public long get_Z() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugTeleportCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_X(long value) { }

	public void set_Y(long value) { }

	public void set_Z(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

