namespace CommonPb;

public sealed class OnboardingGraduationConditionsConfig : IMessage<OnboardingGraduationConditionsConfig>, IMessage, IEquatable<OnboardingGraduationConditionsConfig>, IDeepCloneable<OnboardingGraduationConditionsConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal OnboardingGraduationConditionsConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<OnboardingGraduationConditionsConfig> _parser; //Field offset: 0x0
	public const int OnboardingGraduationConditionsFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private OnboardingGraduationConditions onboardingGraduationConditions_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public OnboardingGraduationConditions OnboardingGraduationConditions
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<OnboardingGraduationConditionsConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static OnboardingGraduationConditionsConfig() { }

	[DebuggerNonUserCode]
	public OnboardingGraduationConditionsConfig() { }

	[DebuggerNonUserCode]
	public OnboardingGraduationConditionsConfig(OnboardingGraduationConditionsConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override OnboardingGraduationConditionsConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(OnboardingGraduationConditionsConfig other) { }

	public static MessageDescriptor get_Descriptor() { }

	public OnboardingGraduationConditions get_OnboardingGraduationConditions() { }

	public static MessageParser<OnboardingGraduationConditionsConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(OnboardingGraduationConditionsConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_OnboardingGraduationConditions(OnboardingGraduationConditions value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

