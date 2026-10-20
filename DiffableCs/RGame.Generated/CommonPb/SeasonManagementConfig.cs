namespace CommonPb;

public sealed class SeasonManagementConfig : IMessage<SeasonManagementConfig>, IMessage, IEquatable<SeasonManagementConfig>, IDeepCloneable<SeasonManagementConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SeasonManagementConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SeasonManagementConfig> _parser; //Field offset: 0x0
	public const int CurrentSeasonFieldNumber = 1; //Field offset: 0x0
	public const int WeeklyQuestsManagementFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SeasonConfig currentSeason_; //Field offset: 0x18
	private WeeklyQuestsManagementConfig weeklyQuestsManagement_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public SeasonConfig CurrentSeason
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
	public static MessageParser<SeasonManagementConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public WeeklyQuestsManagementConfig WeeklyQuestsManagement
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SeasonManagementConfig() { }

	[DebuggerNonUserCode]
	public SeasonManagementConfig() { }

	[DebuggerNonUserCode]
	public SeasonManagementConfig(SeasonManagementConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SeasonManagementConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SeasonManagementConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public SeasonConfig get_CurrentSeason() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SeasonManagementConfig> get_Parser() { }

	public WeeklyQuestsManagementConfig get_WeeklyQuestsManagement() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SeasonManagementConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CurrentSeason(SeasonConfig value) { }

	public void set_WeeklyQuestsManagement(WeeklyQuestsManagementConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

