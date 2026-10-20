namespace Uncapped;

public class AlertEventCreator : MonoBehaviour, IInjectGameDependencies, IInitializeHandler, IReleaseHandler
{
	public IntKey<AlertEventRequirementElement> WelcomeBackRequirement; //Field offset: 0x20
	public IntKey<AlertEventRequirementElement> WelcomeEventRequirement; //Field offset: 0x24
	public IntKey<AlertEventRequirementElement> GameWonEventRequirement; //Field offset: 0x28
	public IntKey<AlertEventRequirementElement> GameLostEventRequirement; //Field offset: 0x2C
	public IntKey<AlertEventRequirementElement> SuddenDeathApproachWinningEventRequirement; //Field offset: 0x30
	public IntKey<AlertEventRequirementElement> SuddenDeathApproachLosingEventRequirement; //Field offset: 0x34
	public IntKey<AlertEventRequirementElement> SuddenDeathWinningEventRequirement; //Field offset: 0x38
	public IntKey<AlertEventRequirementElement> SuddenDeathLosingEventRequirement; //Field offset: 0x3C
	public IntKey<AlertEventRequirementElement> TechFoundryStartedEventRequirement; //Field offset: 0x40
	public IntKey<AlertEventRequirementElement> TechFoundryCompletedEventRequirement; //Field offset: 0x44
	public IntKey<AlertEventRequirementElement> TechAdvancedFoundryStartedRequirement; //Field offset: 0x48
	public IntKey<AlertEventRequirementElement> TechAdvancedFoundryCompletedEventRequirement; //Field offset: 0x4C
	public IntKey<AlertEventRequirementElement> TechStarforgeStartedEventRequirement; //Field offset: 0x50
	public IntKey<AlertEventRequirementElement> TechStarforgeCompletedEventRequirement; //Field offset: 0x54
	public IntKey<AlertEventRequirementElement> TechAdvancedStarforgeStartedEventRequirement; //Field offset: 0x58
	public IntKey<AlertEventRequirementElement> TechAdvancedStarforgeCompletedEventRequirement; //Field offset: 0x5C
	public IntKey<AlertEventRequirementElement> PlayerSprayOnCooldownEventRequirement; //Field offset: 0x60
	public IntKey<AlertEventRequirementElement> ExpansionCreatedEventRequirement; //Field offset: 0x64
	public IntKey<AlertEventRequirementElement> InvalidPlacementEventRequirement; //Field offset: 0x68
	public IntKey<AlertEventRequirementElement> InsufficientSuppyEventRequirement; //Field offset: 0x6C
	public IntKey<AlertEventRequirementElement> InsufficientPrimaryResourceEventRequirement; //Field offset: 0x70
	public IntKey<AlertEventRequirementElement> InsufficientSecondaryResourceEventRequirement; //Field offset: 0x74
	public IntKey<AlertEventRequirementElement> InsufficientHealthEventRequirement; //Field offset: 0x78
	private Simulation _simulation; //Field offset: 0x80
	private TechSystem _techSystem; //Field offset: 0x88
	private UnitManager _unitManager; //Field offset: 0x90
	private ServiceManager _serviceManager; //Field offset: 0x98
	private AnnouncerManager _announcerManager; //Field offset: 0xA0
	private SignalRouter _signalRouter; //Field offset: 0xA8

	public AlertEventCreator() { }

	public override void Initialize() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	private void OnExpansionBuilt(ExpansionBuiltSignal signal) { }

	private void OnInsufficientResources(InsufficientResourcesSignal signal) { }

	private void OnInvalidUnitPlacement(InvalidUnitPlacementSignal signal) { }

	private void OnPlayerPing(PlayerPingSignal signal) { }

	public override void Release() { }

	private void Simulation_GameCompleted(object sender, GameCompletedEventArgs eventData) { }

	private void Simulation_GameCreated(object sender, GameCreatedEventArgs arg) { }

	private void Simulation_SimulationShutdown(object sender, SimulationShutdownEventArgs args) { }

	private void TechSystem_ResearchCompleted(TechResearchEventArgs args) { }

	private void TechSystem_ResearchStarted(TechResearchEventArgs args) { }

	private void TriggerInvalidAbilityAnnouncement(uint abilityId, Nullable<Vector3> worldPosition, IntKey<AlertEventRequirementElement> eventRequirement) { }

	private void TriggerSprayCooldownAnnouncement(SprayCooldownSignal signal) { }

	private void TriggerTechResearchEvent(TechResearchEventArgs args, IntKey<AlertEventRequirementElement> eventRequirement) { }

}

