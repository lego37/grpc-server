namespace FrontPb;

public sealed class ServiceEventNotification : IMessage<ServiceEventNotification>, IMessage, IEquatable<ServiceEventNotification>, IDeepCloneable<ServiceEventNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServiceEventNotification <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<ServiceEventNotification> _parser; //Field offset: 0x0
	public const int FeatureFlagsFieldNumber = 5; //Field offset: 0x0
	public const int NewRewardsFieldNumber = 4; //Field offset: 0x0
	public const int ServiceEventInformationFieldNumber = 6; //Field offset: 0x0
	public const int WeeklyQuestsFieldNumber = 2; //Field offset: 0x0
	public const int PlayerProgressionFieldNumber = 3; //Field offset: 0x0
	public const int DailyQuestsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<QuestRuntimeState> _repeated_dailyQuests_codec; //Field offset: 0x8
	private static readonly FieldCodec<WeeklyQuestsRuntimeState> _repeated_weeklyQuests_codec; //Field offset: 0x10
	private static readonly FieldCodec<GrantedNewReward> _repeated_newRewards_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<QuestRuntimeState> dailyQuests_; //Field offset: 0x18
	private readonly RepeatedField<WeeklyQuestsRuntimeState> weeklyQuests_; //Field offset: 0x20
	private PlayerProgression playerProgression_; //Field offset: 0x28
	private readonly RepeatedField<GrantedNewReward> newRewards_; //Field offset: 0x30
	private ulong featureFlags_; //Field offset: 0x38
	private ServiceEventInformation serviceEventInformation_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public RepeatedField<QuestRuntimeState> DailyQuests
	{
		 get { } //Length: 5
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
	public RepeatedField<GrantedNewReward> NewRewards
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ServiceEventNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerProgression PlayerProgression
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ServiceEventInformation ServiceEventInformation
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeeklyQuestsRuntimeState> WeeklyQuests
	{
		 get { } //Length: 5
	}

	private static ServiceEventNotification() { }

	[DebuggerNonUserCode]
	public ServiceEventNotification() { }

	[DebuggerNonUserCode]
	public ServiceEventNotification(ServiceEventNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ServiceEventNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ServiceEventNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<QuestRuntimeState> get_DailyQuests() { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_FeatureFlags() { }

	public RepeatedField<GrantedNewReward> get_NewRewards() { }

	public static MessageParser<ServiceEventNotification> get_Parser() { }

	public PlayerProgression get_PlayerProgression() { }

	public ServiceEventInformation get_ServiceEventInformation() { }

	public RepeatedField<WeeklyQuestsRuntimeState> get_WeeklyQuests() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ServiceEventNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FeatureFlags(ulong value) { }

	public void set_PlayerProgression(PlayerProgression value) { }

	public void set_ServiceEventInformation(ServiceEventInformation value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

