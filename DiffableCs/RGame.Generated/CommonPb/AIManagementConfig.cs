namespace CommonPb;

public sealed class AIManagementConfig : IMessage<AIManagementConfig>, IMessage, IEquatable<AIManagementConfig>, IDeepCloneable<AIManagementConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIManagementConfig <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<AIManagementConfig> _parser; //Field offset: 0x0
	public const int ConfigsByGameModeFieldNumber = 1; //Field offset: 0x0
	public const int NameConfigFieldNumber = 2; //Field offset: 0x0
	public const int CharacterPresetsFieldNumber = 3; //Field offset: 0x0
	public const int RandomizeCosmeticOptionsFieldNumber = 4; //Field offset: 0x0
	public const int AbTestBotConfigFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<AIConfigsByGameMode> _repeated_configsByGameMode_codec; //Field offset: 0x8
	private static readonly FieldCodec<AICharacter> _repeated_characterPresets_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<AIConfigsByGameMode> configsByGameMode_; //Field offset: 0x18
	private AIPlayerNameConfig nameConfig_; //Field offset: 0x20
	private readonly RepeatedField<AICharacter> characterPresets_; //Field offset: 0x28
	private AICosmeticCollection randomizeCosmeticOptions_; //Field offset: 0x30
	private ABTestingBotConfig abTestBotConfig_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public ABTestingBotConfig AbTestBotConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<AICharacter> CharacterPresets
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AIConfigsByGameMode> ConfigsByGameMode
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public AIPlayerNameConfig NameConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIManagementConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public AICosmeticCollection RandomizeCosmeticOptions
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static AIManagementConfig() { }

	[DebuggerNonUserCode]
	public AIManagementConfig() { }

	[DebuggerNonUserCode]
	public AIManagementConfig(AIManagementConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIManagementConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIManagementConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ABTestingBotConfig get_AbTestBotConfig() { }

	public RepeatedField<AICharacter> get_CharacterPresets() { }

	public RepeatedField<AIConfigsByGameMode> get_ConfigsByGameMode() { }

	public static MessageDescriptor get_Descriptor() { }

	public AIPlayerNameConfig get_NameConfig() { }

	public static MessageParser<AIManagementConfig> get_Parser() { }

	public AICosmeticCollection get_RandomizeCosmeticOptions() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIManagementConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AbTestBotConfig(ABTestingBotConfig value) { }

	public void set_NameConfig(AIPlayerNameConfig value) { }

	public void set_RandomizeCosmeticOptions(AICosmeticCollection value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

