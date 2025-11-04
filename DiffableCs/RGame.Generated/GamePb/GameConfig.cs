namespace GamePb;

public sealed class GameConfig : IMessage<GameConfig>, IMessage, IEquatable<GameConfig>, IDeepCloneable<GameConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameConfig <.cctor>b__112_0() { }

	}

	private static readonly MessageParser<GameConfig> _parser; //Field offset: 0x0
	public const int StatusEffectsFieldNumber = 8; //Field offset: 0x0
	public const int AbilitiesFieldNumber = 10; //Field offset: 0x0
	public const int AttackModifiersFieldNumber = 7; //Field offset: 0x0
	public const int ServerPortNumberFieldNumber = 31; //Field offset: 0x0
	public const int LabelTableFieldNumber = 6; //Field offset: 0x0
	public const int VersionConfigFieldNumber = 32; //Field offset: 0x0
	public const int ModifiersFieldNumber = 5; //Field offset: 0x0
	public const int RngSeedValueFieldNumber = 38; //Field offset: 0x0
	public const int MapFieldNumber = 4; //Field offset: 0x0
	public const int VersionBuildFieldNumber = 33; //Field offset: 0x0
	public const int GlobalFieldNumber = 3; //Field offset: 0x0
	public const int DevelopmentEnvironmentFieldNumber = 35; //Field offset: 0x0
	public const int ArmiesFieldNumber = 2; //Field offset: 0x0
	public const int GameModeFieldNumber = 36; //Field offset: 0x0
	public const int EntitiesFieldNumber = 1; //Field offset: 0x0
	public const int IsCustomGameFieldNumber = 37; //Field offset: 0x0
	public const int DllProfileFieldNumber = 34; //Field offset: 0x0
	public const int TargetPriorityFiltersFieldNumber = 9; //Field offset: 0x0
	private static readonly FieldCodec<EntityConfig> _repeated_entities_codec; //Field offset: 0x8
	private static readonly FieldCodec<ArmyConfig> _repeated_armies_codec; //Field offset: 0x10
	private static readonly FieldCodec<ModifierConfig> _repeated_modifiers_codec; //Field offset: 0x18
	private static readonly FieldCodec<EntityLabel> _repeated_labelTable_codec; //Field offset: 0x20
	private static readonly FieldCodec<AttackModifierConfig> _repeated_attackModifiers_codec; //Field offset: 0x28
	private static readonly FieldCodec<StatusEffectConfig> _repeated_statusEffects_codec; //Field offset: 0x30
	private static readonly FieldCodec<TargetPriorityFilterConfig> _repeated_targetPriorityFilters_codec; //Field offset: 0x38
	private static readonly FieldCodec<AbilityConfig> _repeated_abilities_codec; //Field offset: 0x40
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<EntityConfig> entities_; //Field offset: 0x18
	private readonly RepeatedField<ArmyConfig> armies_; //Field offset: 0x20
	private GlobalConfig global_; //Field offset: 0x28
	private MapConfig map_; //Field offset: 0x30
	private readonly RepeatedField<ModifierConfig> modifiers_; //Field offset: 0x38
	private readonly RepeatedField<EntityLabel> labelTable_; //Field offset: 0x40
	private readonly RepeatedField<AttackModifierConfig> attackModifiers_; //Field offset: 0x48
	private readonly RepeatedField<StatusEffectConfig> statusEffects_; //Field offset: 0x50
	private readonly RepeatedField<TargetPriorityFilterConfig> targetPriorityFilters_; //Field offset: 0x58
	private readonly RepeatedField<AbilityConfig> abilities_; //Field offset: 0x60
	private int serverPortNumber_; //Field offset: 0x68
	private VersionConfig versionConfig_; //Field offset: 0x70
	private VersionBuild versionBuild_; //Field offset: 0x78
	private DllProfile dllProfile_; //Field offset: 0x80
	private bool developmentEnvironment_; //Field offset: 0x88
	private GameMode gameMode_; //Field offset: 0x8C
	private bool isCustomGame_; //Field offset: 0x90
	private ulong rngSeedValue_; //Field offset: 0x98

	[DebuggerNonUserCode]
	public RepeatedField<AbilityConfig> Abilities
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<ArmyConfig> Armies
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AttackModifierConfig> AttackModifiers
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public bool DevelopmentEnvironment
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public DllProfile DllProfile
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<EntityConfig> Entities
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public GlobalConfig Global
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool IsCustomGame
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public RepeatedField<EntityLabel> LabelTable
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public MapConfig Map
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<ModifierConfig> Modifiers
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ulong RngSeedValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public int ServerPortNumber
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<StatusEffectConfig> StatusEffects
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<TargetPriorityFilterConfig> TargetPriorityFilters
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public VersionBuild VersionBuild
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public VersionConfig VersionConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static GameConfig() { }

	[DebuggerNonUserCode]
	public GameConfig() { }

	[DebuggerNonUserCode]
	public GameConfig(GameConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GameConfig other) { }

	public RepeatedField<AbilityConfig> get_Abilities() { }

	public RepeatedField<ArmyConfig> get_Armies() { }

	public RepeatedField<AttackModifierConfig> get_AttackModifiers() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_DevelopmentEnvironment() { }

	public DllProfile get_DllProfile() { }

	public RepeatedField<EntityConfig> get_Entities() { }

	public GameMode get_GameMode() { }

	public GlobalConfig get_Global() { }

	public bool get_IsCustomGame() { }

	public RepeatedField<EntityLabel> get_LabelTable() { }

	public MapConfig get_Map() { }

	public RepeatedField<ModifierConfig> get_Modifiers() { }

	public static MessageParser<GameConfig> get_Parser() { }

	public ulong get_RngSeedValue() { }

	public int get_ServerPortNumber() { }

	public RepeatedField<StatusEffectConfig> get_StatusEffects() { }

	public RepeatedField<TargetPriorityFilterConfig> get_TargetPriorityFilters() { }

	public VersionBuild get_VersionBuild() { }

	public VersionConfig get_VersionConfig() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DevelopmentEnvironment(bool value) { }

	public void set_DllProfile(DllProfile value) { }

	public void set_GameMode(GameMode value) { }

	public void set_Global(GlobalConfig value) { }

	public void set_IsCustomGame(bool value) { }

	public void set_Map(MapConfig value) { }

	public void set_RngSeedValue(ulong value) { }

	public void set_ServerPortNumber(int value) { }

	public void set_VersionBuild(VersionBuild value) { }

	public void set_VersionConfig(VersionConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

