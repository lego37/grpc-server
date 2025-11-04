namespace GamePb;

public sealed class Hardpoint : IMessage<Hardpoint>, IMessage, IEquatable<Hardpoint>, IDeepCloneable<Hardpoint>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Hardpoint <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<Hardpoint> _parser; //Field offset: 0x0
	public const int PositionFieldNumber = 1; //Field offset: 0x0
	public const int RotationFieldNumber = 2; //Field offset: 0x0
	public const int PayloadRotationFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Position position_; //Field offset: 0x18
	private Rotation rotation_; //Field offset: 0x20
	private Rotation payloadRotation_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<Hardpoint> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public Rotation PayloadRotation
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Position Position
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Rotation Rotation
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static Hardpoint() { }

	[DebuggerNonUserCode]
	public Hardpoint() { }

	[DebuggerNonUserCode]
	public Hardpoint(Hardpoint other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override Hardpoint Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(Hardpoint other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<Hardpoint> get_Parser() { }

	public Rotation get_PayloadRotation() { }

	public Position get_Position() { }

	public Rotation get_Rotation() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Hardpoint other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PayloadRotation(Rotation value) { }

	public void set_Position(Position value) { }

	public void set_Rotation(Rotation value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

