namespace CommonPb;

public sealed class DailyLoginRewardTrackRuntimeState : IMessage<DailyLoginRewardTrackRuntimeState>, IMessage, IEquatable<DailyLoginRewardTrackRuntimeState>, IDeepCloneable<DailyLoginRewardTrackRuntimeState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DailyLoginRewardTrackRuntimeState <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DailyLoginRewardTrackRuntimeState> _parser; //Field offset: 0x0
	public const int DailyLoginRewardTrackConfigFieldNumber = 1; //Field offset: 0x0
	public const int DailyLoginRewardTrackStateFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private DailyLoginRewardTrackConfig dailyLoginRewardTrackConfig_; //Field offset: 0x18
	private DailyLoginRewardTrackState dailyLoginRewardTrackState_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackConfig DailyLoginRewardTrackConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackState DailyLoginRewardTrackState
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DailyLoginRewardTrackRuntimeState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DailyLoginRewardTrackRuntimeState() { }

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackRuntimeState() { }

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackRuntimeState(DailyLoginRewardTrackRuntimeState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DailyLoginRewardTrackRuntimeState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DailyLoginRewardTrackRuntimeState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public DailyLoginRewardTrackConfig get_DailyLoginRewardTrackConfig() { }

	public DailyLoginRewardTrackState get_DailyLoginRewardTrackState() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DailyLoginRewardTrackRuntimeState> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DailyLoginRewardTrackRuntimeState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DailyLoginRewardTrackConfig(DailyLoginRewardTrackConfig value) { }

	public void set_DailyLoginRewardTrackState(DailyLoginRewardTrackState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

