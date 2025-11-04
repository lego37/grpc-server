namespace CommonPb;

public sealed class DailyLoginRewardTrackConfig : IMessage<DailyLoginRewardTrackConfig>, IMessage, IEquatable<DailyLoginRewardTrackConfig>, IDeepCloneable<DailyLoginRewardTrackConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DailyLoginRewardTrackConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DailyLoginRewardTrackConfig> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int ItemsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<DailyLoginRewardItemConfig> _repeated_items_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint id_; //Field offset: 0x18
	private readonly RepeatedField<DailyLoginRewardItemConfig> items_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint Id
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<DailyLoginRewardItemConfig> Items
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<DailyLoginRewardTrackConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DailyLoginRewardTrackConfig() { }

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackConfig() { }

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackConfig(DailyLoginRewardTrackConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DailyLoginRewardTrackConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DailyLoginRewardTrackConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Id() { }

	public RepeatedField<DailyLoginRewardItemConfig> get_Items() { }

	public static MessageParser<DailyLoginRewardTrackConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DailyLoginRewardTrackConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Id(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

