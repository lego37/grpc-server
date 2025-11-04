namespace CommonPb;

public sealed class GameAnalyticsStatTracker : IMessage<GameAnalyticsStatTracker>, IMessage, IEquatable<GameAnalyticsStatTracker>, IDeepCloneable<GameAnalyticsStatTracker>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameAnalyticsStatTracker <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<GameAnalyticsStatTracker> _parser; //Field offset: 0x0
	public const int ArmyStatTrackersFieldNumber = 1; //Field offset: 0x0
	public const int ArmyTimestampsFieldNumber = 2; //Field offset: 0x0
	public const int ArmyConcededFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<ArmyGameAnalyticsTracker> _repeated_armyStatTrackers_codec; //Field offset: 0x8
	private static readonly FieldCodec<ArmyTimestamps> _repeated_armyTimestamps_codec; //Field offset: 0x10
	private static readonly FieldCodec<Boolean> _repeated_armyConceded_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ArmyGameAnalyticsTracker> armyStatTrackers_; //Field offset: 0x18
	private readonly RepeatedField<ArmyTimestamps> armyTimestamps_; //Field offset: 0x20
	private readonly RepeatedField<Boolean> armyConceded_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public RepeatedField<Boolean> ArmyConceded
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<ArmyGameAnalyticsTracker> ArmyStatTrackers
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<ArmyTimestamps> ArmyTimestamps
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameAnalyticsStatTracker> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GameAnalyticsStatTracker() { }

	[DebuggerNonUserCode]
	public GameAnalyticsStatTracker() { }

	[DebuggerNonUserCode]
	public GameAnalyticsStatTracker(GameAnalyticsStatTracker other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameAnalyticsStatTracker Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameAnalyticsStatTracker other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<Boolean> get_ArmyConceded() { }

	public RepeatedField<ArmyGameAnalyticsTracker> get_ArmyStatTrackers() { }

	public RepeatedField<ArmyTimestamps> get_ArmyTimestamps() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GameAnalyticsStatTracker> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameAnalyticsStatTracker other) { }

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

