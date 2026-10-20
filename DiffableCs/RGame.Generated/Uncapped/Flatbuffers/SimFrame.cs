namespace Uncapped.Flatbuffers;

public struct SimFrame : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public Nullable<ActivationDataBuffer> Activation
	{
		 get { } //Length: 303
	}

	public Nullable<EntityVec4Buffer> AimingRotations
	{
		 get { } //Length: 303
	}

	public Nullable<EntityIntBuffer> ArmyIds
	{
		 get { } //Length: 303
	}

	public Nullable<ArmyResourcesBuffer> ArmyResources
	{
		 get { } //Length: 303
	}

	public Nullable<AttackCycleInfoBuffer> AttackCycles
	{
		 get { } //Length: 303
	}

	public Nullable<BalanceOfPower> BalanceOfPower
	{
		 get { } //Length: 303
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public Nullable<EntityCapacityBuffer> Capacities
	{
		 get { } //Length: 303
	}

	public Nullable<EntityAbilityChargesBuffer> Charges
	{
		 get { } //Length: 303
	}

	public Nullable<EntityCommands> Commands
	{
		 get { } //Length: 303
	}

	public int Frame
	{
		 get { } //Length: 64
	}

	public Nullable<GameState> GameState
	{
		 get { } //Length: 303
	}

	public Nullable<EntityHealthBuffer> Health
	{
		 get { } //Length: 303
	}

	public Nullable<HitByBuffer> HitEvents
	{
		 get { } //Length: 303
	}

	public Nullable<EntityHQDataBuffer> Hq
	{
		 get { } //Length: 303
	}

	public Nullable<InsufficienciesBuffer> Insufficiencies
	{
		 get { } //Length: 303
	}

	public Nullable<EntityIntBuffer> Labels
	{
		 get { } //Length: 303
	}

	public uint LocalAlliance
	{
		 get { } //Length: 64
	}

	public Nullable<EntityVec3Buffer> Positions
	{
		 get { } //Length: 303
	}

	public Nullable<EntityIntBuffer> PresentationLabels
	{
		 get { } //Length: 303
	}

	public Nullable<ResourceBuildingDataBuffer> ResouceBuildings
	{
		 get { } //Length: 303
	}

	public Nullable<EntityVec4Buffer> Rotations
	{
		 get { } //Length: 303
	}

	public Nullable<SelfDestructAuthorizationBuffer> SelfDestructAuthorizations
	{
		 get { } //Length: 303
	}

	public Nullable<SetupTimeBuffer> SetupTimes
	{
		 get { } //Length: 303
	}

	public Nullable<SimStats> SimStats
	{
		 get { } //Length: 303
	}

	public Nullable<EntityIntBuffer> SpatialClusters
	{
		 get { } //Length: 303
	}

	public Nullable<EntityIntBuffer> States
	{
		 get { } //Length: 303
	}

	public Nullable<EntityStatusEffectsBuffer> StatusEffects
	{
		 get { } //Length: 303
	}

	public Nullable<EntityIntBuffer> Targets
	{
		 get { } //Length: 303
	}

	public Nullable<EntityTechInfoBuffer> TechInfos
	{
		 get { } //Length: 303
	}

	public Nullable<EntityIntBuffer> Types
	{
		 get { } //Length: 303
	}

	public Nullable<EntityVec3Buffer> Velocities
	{
		 get { } //Length: 303
	}

	public SimFrame __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddActivation(FlatBufferBuilder builder, Offset<ActivationDataBuffer> activationOffset) { }

	public static void AddAimingRotations(FlatBufferBuilder builder, Offset<EntityVec4Buffer> aimingRotationsOffset) { }

	public static void AddArmyIds(FlatBufferBuilder builder, Offset<EntityIntBuffer> armyIdsOffset) { }

	public static void AddArmyResources(FlatBufferBuilder builder, Offset<ArmyResourcesBuffer> armyResourcesOffset) { }

	public static void AddAttackCycles(FlatBufferBuilder builder, Offset<AttackCycleInfoBuffer> attackCyclesOffset) { }

	public static void AddBalanceOfPower(FlatBufferBuilder builder, Offset<BalanceOfPower> balanceOfPowerOffset) { }

	public static void AddCapacities(FlatBufferBuilder builder, Offset<EntityCapacityBuffer> capacitiesOffset) { }

	public static void AddCharges(FlatBufferBuilder builder, Offset<EntityAbilityChargesBuffer> chargesOffset) { }

	public static void AddCommands(FlatBufferBuilder builder, Offset<EntityCommands> commandsOffset) { }

	public static void AddFrame(FlatBufferBuilder builder, int frame) { }

	public static void AddGameState(FlatBufferBuilder builder, Offset<GameState> gameStateOffset) { }

	public static void AddHealth(FlatBufferBuilder builder, Offset<EntityHealthBuffer> healthOffset) { }

	public static void AddHitEvents(FlatBufferBuilder builder, Offset<HitByBuffer> hitEventsOffset) { }

	public static void AddHq(FlatBufferBuilder builder, Offset<EntityHQDataBuffer> hqOffset) { }

	public static void AddInsufficiencies(FlatBufferBuilder builder, Offset<InsufficienciesBuffer> insufficienciesOffset) { }

	public static void AddLabels(FlatBufferBuilder builder, Offset<EntityIntBuffer> labelsOffset) { }

	public static void AddLocalAlliance(FlatBufferBuilder builder, uint localAlliance) { }

	public static void AddPositions(FlatBufferBuilder builder, Offset<EntityVec3Buffer> positionsOffset) { }

	public static void AddPresentationLabels(FlatBufferBuilder builder, Offset<EntityIntBuffer> presentationLabelsOffset) { }

	public static void AddResouceBuildings(FlatBufferBuilder builder, Offset<ResourceBuildingDataBuffer> resouceBuildingsOffset) { }

	public static void AddRotations(FlatBufferBuilder builder, Offset<EntityVec4Buffer> rotationsOffset) { }

	public static void AddSelfDestructAuthorizations(FlatBufferBuilder builder, Offset<SelfDestructAuthorizationBuffer> selfDestructAuthorizationsOffset) { }

	public static void AddSetupTimes(FlatBufferBuilder builder, Offset<SetupTimeBuffer> setupTimesOffset) { }

	public static void AddSimStats(FlatBufferBuilder builder, Offset<SimStats> simStatsOffset) { }

	public static void AddSpatialClusters(FlatBufferBuilder builder, Offset<EntityIntBuffer> spatialClustersOffset) { }

	public static void AddStates(FlatBufferBuilder builder, Offset<EntityIntBuffer> statesOffset) { }

	public static void AddStatusEffects(FlatBufferBuilder builder, Offset<EntityStatusEffectsBuffer> statusEffectsOffset) { }

	public static void AddTargets(FlatBufferBuilder builder, Offset<EntityIntBuffer> targetsOffset) { }

	public static void AddTechInfos(FlatBufferBuilder builder, Offset<EntityTechInfoBuffer> techInfosOffset) { }

	public static void AddTypes(FlatBufferBuilder builder, Offset<EntityIntBuffer> typesOffset) { }

	public static void AddVelocities(FlatBufferBuilder builder, Offset<EntityVec3Buffer> velocitiesOffset) { }

	public static Offset<SimFrame> CreateSimFrame(FlatBufferBuilder builder, int frame = 0, uint local_alliance = 0, Offset<EntityIntBuffer> army_idsOffset = null, Offset<EntityIntBuffer> typesOffset = null, Offset<EntityIntBuffer> statesOffset = null, Offset<EntityHealthBuffer> healthOffset = null, Offset<EntityIntBuffer> targetsOffset = null, Offset<EntityVec3Buffer> positionsOffset = null, Offset<EntityVec4Buffer> rotationsOffset = null, Offset<EntityVec4Buffer> aiming_rotationsOffset = null, Offset<EntityVec3Buffer> velocitiesOffset = null, Offset<EntityIntBuffer> labelsOffset = null, Offset<ActivationDataBuffer> activationOffset = null, Offset<EntityHQDataBuffer> hqOffset = null, Offset<EntityTechInfoBuffer> tech_infosOffset = null, Offset<EntityCommands> commandsOffset = null, Offset<EntityAbilityChargesBuffer> chargesOffset = null, Offset<EntityStatusEffectsBuffer> status_effectsOffset = null, Offset<EntityCapacityBuffer> capacitiesOffset = null, Offset<HitByBuffer> hit_eventsOffset = null, Offset<BalanceOfPower> balance_of_powerOffset = null, Offset<ArmyResourcesBuffer> army_resourcesOffset = null, Offset<ResourceBuildingDataBuffer> resouce_buildingsOffset = null, Offset<GameState> game_stateOffset = null, Offset<InsufficienciesBuffer> insufficienciesOffset = null, Offset<SelfDestructAuthorizationBuffer> self_destruct_authorizationsOffset = null, Offset<EntityIntBuffer> presentation_labelsOffset = null, Offset<SetupTimeBuffer> setup_timesOffset = null, Offset<SimStats> sim_statsOffset = null, Offset<EntityIntBuffer> spatial_clustersOffset = null, Offset<AttackCycleInfoBuffer> attack_cyclesOffset = null) { }

	public static Offset<SimFrame> EndSimFrame(FlatBufferBuilder builder) { }

	public static void FinishSimFrameBuffer(FlatBufferBuilder builder, Offset<SimFrame> offset) { }

	public static void FinishSizePrefixedSimFrameBuffer(FlatBufferBuilder builder, Offset<SimFrame> offset) { }

	public Nullable<ActivationDataBuffer> get_Activation() { }

	public Nullable<EntityVec4Buffer> get_AimingRotations() { }

	public Nullable<EntityIntBuffer> get_ArmyIds() { }

	public Nullable<ArmyResourcesBuffer> get_ArmyResources() { }

	public Nullable<AttackCycleInfoBuffer> get_AttackCycles() { }

	public Nullable<BalanceOfPower> get_BalanceOfPower() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Nullable<EntityCapacityBuffer> get_Capacities() { }

	public Nullable<EntityAbilityChargesBuffer> get_Charges() { }

	public Nullable<EntityCommands> get_Commands() { }

	public int get_Frame() { }

	public Nullable<GameState> get_GameState() { }

	public Nullable<EntityHealthBuffer> get_Health() { }

	public Nullable<HitByBuffer> get_HitEvents() { }

	public Nullable<EntityHQDataBuffer> get_Hq() { }

	public Nullable<InsufficienciesBuffer> get_Insufficiencies() { }

	public Nullable<EntityIntBuffer> get_Labels() { }

	public uint get_LocalAlliance() { }

	public Nullable<EntityVec3Buffer> get_Positions() { }

	public Nullable<EntityIntBuffer> get_PresentationLabels() { }

	public Nullable<ResourceBuildingDataBuffer> get_ResouceBuildings() { }

	public Nullable<EntityVec4Buffer> get_Rotations() { }

	public Nullable<SelfDestructAuthorizationBuffer> get_SelfDestructAuthorizations() { }

	public Nullable<SetupTimeBuffer> get_SetupTimes() { }

	public Nullable<SimStats> get_SimStats() { }

	public Nullable<EntityIntBuffer> get_SpatialClusters() { }

	public Nullable<EntityIntBuffer> get_States() { }

	public Nullable<EntityStatusEffectsBuffer> get_StatusEffects() { }

	public Nullable<EntityIntBuffer> get_Targets() { }

	public Nullable<EntityTechInfoBuffer> get_TechInfos() { }

	public Nullable<EntityIntBuffer> get_Types() { }

	public Nullable<EntityVec3Buffer> get_Velocities() { }

	public static SimFrame GetRootAsSimFrame(ByteBuffer _bb, SimFrame obj) { }

	public static SimFrame GetRootAsSimFrame(ByteBuffer _bb) { }

	public static void StartSimFrame(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

