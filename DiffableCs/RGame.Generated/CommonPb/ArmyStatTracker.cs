namespace CommonPb;

public sealed class ArmyStatTracker : IMessage<ArmyStatTracker>, IMessage, IEquatable<ArmyStatTracker>, IDeepCloneable<ArmyStatTracker>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ArmyStatTracker <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ArmyStatTracker> _parser; //Field offset: 0x0
	public const int StatsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<StatSource> _repeated_stats_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<StatSource> stats_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ArmyStatTracker> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<StatSource> Stats
	{
		 get { } //Length: 5
	}

	private static ArmyStatTracker() { }

	[DebuggerNonUserCode]
	public ArmyStatTracker() { }

	[DebuggerNonUserCode]
	public ArmyStatTracker(ArmyStatTracker other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ArmyStatTracker Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ArmyStatTracker other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ArmyStatTracker> get_Parser() { }

	public RepeatedField<StatSource> get_Stats() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ArmyStatTracker other) { }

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

