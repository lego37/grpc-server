namespace CommonPb;

public sealed class ServiceDataConfig : IMessage<ServiceDataConfig>, IMessage, IEquatable<ServiceDataConfig>, IDeepCloneable<ServiceDataConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServiceDataConfig <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<ServiceDataConfig> _parser; //Field offset: 0x0
	public const int SurveyConfigFieldNumber = 7; //Field offset: 0x0
	public const int SocialLinkConfigFieldNumber = 6; //Field offset: 0x0
	public const int ServiceGeneralSettingsConfigFieldNumber = 5; //Field offset: 0x0
	public const int RestrictedRegionConfigFieldNumber = 8; //Field offset: 0x0
	public const int MatchmakingRegionConfigFieldNumber = 3; //Field offset: 0x0
	public const int AiConfigFieldNumber = 4; //Field offset: 0x0
	public const int FreeUnitRotationConfigFieldNumber = 2; //Field offset: 0x0
	public const int ProgressionConfigFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionManagementConfig progressionConfig_; //Field offset: 0x18
	private FreeUnitRotationManagementConfig freeUnitRotationConfig_; //Field offset: 0x20
	private MatchmakingRegionManagementConfig matchmakingRegionConfig_; //Field offset: 0x28
	private AIManagementConfig aiConfig_; //Field offset: 0x30
	private ServiceGeneralSettingsConfig serviceGeneralSettingsConfig_; //Field offset: 0x38
	private SocialLinkConfig socialLinkConfig_; //Field offset: 0x40
	private SurveyManagementConfig surveyConfig_; //Field offset: 0x48
	private RestrictedRegionManagementConfig restrictedRegionConfig_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public AIManagementConfig AiConfig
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
	public FreeUnitRotationManagementConfig FreeUnitRotationConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public MatchmakingRegionManagementConfig MatchmakingRegionConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ServiceDataConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProgressionManagementConfig ProgressionConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RestrictedRegionManagementConfig RestrictedRegionConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ServiceGeneralSettingsConfig ServiceGeneralSettingsConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SocialLinkConfig SocialLinkConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SurveyManagementConfig SurveyConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ServiceDataConfig() { }

	[DebuggerNonUserCode]
	public ServiceDataConfig() { }

	[DebuggerNonUserCode]
	public ServiceDataConfig(ServiceDataConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ServiceDataConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ServiceDataConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AIManagementConfig get_AiConfig() { }

	public static MessageDescriptor get_Descriptor() { }

	public FreeUnitRotationManagementConfig get_FreeUnitRotationConfig() { }

	public MatchmakingRegionManagementConfig get_MatchmakingRegionConfig() { }

	public static MessageParser<ServiceDataConfig> get_Parser() { }

	public ProgressionManagementConfig get_ProgressionConfig() { }

	public RestrictedRegionManagementConfig get_RestrictedRegionConfig() { }

	public ServiceGeneralSettingsConfig get_ServiceGeneralSettingsConfig() { }

	public SocialLinkConfig get_SocialLinkConfig() { }

	public SurveyManagementConfig get_SurveyConfig() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ServiceDataConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiConfig(AIManagementConfig value) { }

	public void set_FreeUnitRotationConfig(FreeUnitRotationManagementConfig value) { }

	public void set_MatchmakingRegionConfig(MatchmakingRegionManagementConfig value) { }

	public void set_ProgressionConfig(ProgressionManagementConfig value) { }

	public void set_RestrictedRegionConfig(RestrictedRegionManagementConfig value) { }

	public void set_ServiceGeneralSettingsConfig(ServiceGeneralSettingsConfig value) { }

	public void set_SocialLinkConfig(SocialLinkConfig value) { }

	public void set_SurveyConfig(SurveyManagementConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

