namespace CommonPb;

public sealed class AccountData : IMessage<AccountData>, IMessage, IEquatable<AccountData>, IDeepCloneable<AccountData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AccountData <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<AccountData> _parser; //Field offset: 0x0
	public const int FeatureFlagsFieldNumber = 1; //Field offset: 0x0
	public const int GameHistoryFieldNumber = 2; //Field offset: 0x0
	public const int RatingsFieldNumber = 3; //Field offset: 0x0
	public const int AiDifficultyLevelFieldNumber = 4; //Field offset: 0x0
	public const int SurveysCompletedFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong featureFlags_; //Field offset: 0x18
	private RecentGameHistory gameHistory_; //Field offset: 0x20
	private RatingsData ratings_; //Field offset: 0x28
	private int aiDifficultyLevel_; //Field offset: 0x30
	private SurveysCompleted surveysCompleted_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public int AiDifficultyLevel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ulong FeatureFlags
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RecentGameHistory GameHistory
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<AccountData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RatingsData Ratings
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SurveysCompleted SurveysCompleted
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static AccountData() { }

	[DebuggerNonUserCode]
	public AccountData() { }

	[DebuggerNonUserCode]
	public AccountData(AccountData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AccountData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AccountData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public int get_AiDifficultyLevel() { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_FeatureFlags() { }

	public RecentGameHistory get_GameHistory() { }

	public static MessageParser<AccountData> get_Parser() { }

	public RatingsData get_Ratings() { }

	public SurveysCompleted get_SurveysCompleted() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AccountData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiDifficultyLevel(int value) { }

	public void set_FeatureFlags(ulong value) { }

	public void set_GameHistory(RecentGameHistory value) { }

	public void set_Ratings(RatingsData value) { }

	public void set_SurveysCompleted(SurveysCompleted value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

