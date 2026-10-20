namespace CommonPb;

public sealed class OnboardingGraduationConditions : IMessage<OnboardingGraduationConditions>, IMessage, IEquatable<OnboardingGraduationConditions>, IDeepCloneable<OnboardingGraduationConditions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal OnboardingGraduationConditions <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<OnboardingGraduationConditions> _parser; //Field offset: 0x0
	public const int TotalRankedGamesPlayedFieldNumber = 1; //Field offset: 0x0
	public const int ExternalRatingThresholdFieldNumber = 2; //Field offset: 0x0
	public const int TotalGamesPlayedFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong totalRankedGamesPlayed_; //Field offset: 0x18
	private int externalRatingThreshold_; //Field offset: 0x20
	private ulong totalGamesPlayed_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ExternalRatingThreshold
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<OnboardingGraduationConditions> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ulong TotalGamesPlayed
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong TotalRankedGamesPlayed
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static OnboardingGraduationConditions() { }

	[DebuggerNonUserCode]
	public OnboardingGraduationConditions() { }

	[DebuggerNonUserCode]
	public OnboardingGraduationConditions(OnboardingGraduationConditions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override OnboardingGraduationConditions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(OnboardingGraduationConditions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ExternalRatingThreshold() { }

	public static MessageParser<OnboardingGraduationConditions> get_Parser() { }

	public ulong get_TotalGamesPlayed() { }

	public ulong get_TotalRankedGamesPlayed() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(OnboardingGraduationConditions other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ExternalRatingThreshold(int value) { }

	public void set_TotalGamesPlayed(ulong value) { }

	public void set_TotalRankedGamesPlayed(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

