namespace Uncapped;

public class StaticGameData
{
	private GlobalConfig _globalConfig; //Field offset: 0x10
	private Dictionary<IntKey`1<UnitType>, EntityConfig> _entityConfigs; //Field offset: 0x18
	private Dictionary<IntKey`1<AttackModifier>, AttackModifierConfig> _attackModifierConfigs; //Field offset: 0x20
	private Dictionary<IntKey`1<Ability>, AbilityConfig> _abilityConfigs; //Field offset: 0x28
	private Dictionary<IntKey`1<TargetPriorityFilterType>, TargetPriorityFilterConfig> _targetPriorityFilters; //Field offset: 0x30
	[CompilerGenerated]
	private int <ArmyCount>k__BackingField; //Field offset: 0x38
	private UInt32[] _armyAlliances; //Field offset: 0x40
	private List<List`1<UInt32>> _allianceArmies; //Field offset: 0x48
	private List<ArmyModifiers> _armyModifiers; //Field offset: 0x50
	private Simulation _simulation; //Field offset: 0x58
	[CompilerGenerated]
	private string <GameConfigHash>k__BackingField; //Field offset: 0x60

	public IReadOnlyList<List`1<UInt32>> AllianceArmies
	{
		 get { } //Length: 5
	}

	public private int ArmyCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IReadOnlyList<ArmyModifiers> ArmyModifiers
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<IntKey`1<UnitType>, EntityConfig> EntityConfigs
	{
		 get { } //Length: 5
	}

	public private string GameConfigHash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public GlobalConfig Global
	{
		 get { } //Length: 5
	}

	public StaticGameData(Simulation simulation) { }

	public void FromProto(GameConfig gameConfig) { }

	public IReadOnlyList<List`1<UInt32>> get_AllianceArmies() { }

	[CompilerGenerated]
	public int get_ArmyCount() { }

	public IReadOnlyList<ArmyModifiers> get_ArmyModifiers() { }

	public IReadOnlyDictionary<IntKey`1<UnitType>, EntityConfig> get_EntityConfigs() { }

	[CompilerGenerated]
	public string get_GameConfigHash() { }

	public GlobalConfig get_Global() { }

	public AbilityConfig GetAbilityConfig(IntKey<Ability> abilityId) { }

	public AbilityConfig GetAbilityConfig(uint abilityId) { }

	public uint GetArmyAllianceId(uint armyId) { }

	public int GetArmyCountForAllianceId(uint allianceId) { }

	public AttackModifierConfig GetAttackModifierConfig(uint id) { }

	public AttackModifierConfig GetAttackModifierConfig(IntKey<AttackModifier> key) { }

	public EntityConfig GetEntityConfig(uint type) { }

	public EntityConfig GetEntityConfig(IntKey<UnitType> entityKey) { }

	public TargetPriorityFilterConfig GetTargetPriorityFilterConfig(IntKey<TargetPriorityFilterType> targetPriorityFilterKey) { }

	public AbilityConfig ResolveAbilityConfigFromGroup(uint entityType, AbilityGroup abilityGroup) { }

	public AbilityConfig ResolveAbilityConfigFromGroup(IntKey<UnitType> entityKey, AbilityGroup abilityGroup) { }

	public static AbilityConfig ResolveAbilityConfigFromGroup(EntityConfig entityConfig, AbilityGroup abilityGroup) { }

	public TargetAbilityConstraintConfig ResolveTargetAbilityConstraintFromGroup(IntKey<UnitType> entityKey, AbilityGroup abilityGroup) { }

	[CompilerGenerated]
	private void set_ArmyCount(int value) { }

	[CompilerGenerated]
	private void set_GameConfigHash(string value) { }

}

