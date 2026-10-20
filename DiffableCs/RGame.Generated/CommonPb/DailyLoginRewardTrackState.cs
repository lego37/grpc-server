namespace CommonPb;

public sealed class DailyLoginRewardTrackState : IMessage<DailyLoginRewardTrackState>, IMessage, IEquatable<DailyLoginRewardTrackState>, IDeepCloneable<DailyLoginRewardTrackState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DailyLoginRewardTrackState <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<DailyLoginRewardTrackState> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int ItemsFieldNumber = 2; //Field offset: 0x0
	public const int UnixTimeSecondsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<DailyLoginRewardItemState> _repeated_items_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private DailyLoginRewardTrackKey key_; //Field offset: 0x18
	private readonly RepeatedField<DailyLoginRewardItemState> items_; //Field offset: 0x20
	private long unixTimeSeconds_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<DailyLoginRewardItemState> Items
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackKey Key
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<DailyLoginRewardTrackState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long UnixTimeSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DailyLoginRewardTrackState() { }

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackState() { }

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackState(DailyLoginRewardTrackState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DailyLoginRewardTrackState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DailyLoginRewardTrackState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<DailyLoginRewardItemState> get_Items() { }

	public DailyLoginRewardTrackKey get_Key() { }

	public static MessageParser<DailyLoginRewardTrackState> get_Parser() { }

	public long get_UnixTimeSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DailyLoginRewardTrackState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Key(DailyLoginRewardTrackKey value) { }

	public void set_UnixTimeSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

