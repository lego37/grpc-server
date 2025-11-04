namespace GamePb;

public sealed class TargetGroundCommandData : IMessage<TargetGroundCommandData>, IMessage, IEquatable<TargetGroundCommandData>, IDeepCloneable<TargetGroundCommandData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TargetGroundCommandData <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<TargetGroundCommandData> _parser; //Field offset: 0x0
	public const int PositionFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Position position_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<TargetGroundCommandData> Parser
	{
		 get { } //Length: 83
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

	private static TargetGroundCommandData() { }

	[DebuggerNonUserCode]
	public TargetGroundCommandData() { }

	[DebuggerNonUserCode]
	public TargetGroundCommandData(TargetGroundCommandData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override TargetGroundCommandData Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(TargetGroundCommandData other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<TargetGroundCommandData> get_Parser() { }

	public Position get_Position() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(TargetGroundCommandData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Position(Position value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

