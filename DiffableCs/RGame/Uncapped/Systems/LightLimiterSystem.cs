namespace Uncapped.Systems;

public class LightLimiterSystem : IGameplaySystem
{
	private struct EntityLightActivation
	{
		public uint EntityId; //Field offset: 0x0
		public Light Light; //Field offset: 0x8
		public Nullable<ValidatedLightSignal> LightSignal; //Field offset: 0x10

		public EntityLightActivation(uint entityId, Light light, Nullable<ValidatedLightSignal> lightSignal) { }

	}

	private const int EnvironmentLightCountInFrustumBudget = 24; //Field offset: 0x0
	private const int MaxOnScreenLightCount = 64; //Field offset: 0x0
	private const int MaxLightsPerEntity = 8; //Field offset: 0x0
	private int _prevEnvironmentLightsSeen; //Field offset: 0x10
	private int _maxEnvironmentLightsSeen; //Field offset: 0x14
	private HashSet<Light> _environmentLightsForBudgetReporting; //Field offset: 0x18
	private SignalRouter _signalRouter; //Field offset: 0x20
	private ComponentArrayBuffer<Light> _entityLights; //Field offset: 0x28
	private Simulation _simulation; //Field offset: 0x30
	private PriorityQueue<EntityLightActivation, Int32> _lightLimitingPriorityQueue; //Field offset: 0x38
	private List<Light> _lightScratchPad; //Field offset: 0x40

	public LightLimiterSystem(IGameDependenciesProvider dependencies) { }

	private void BeginContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	private void LimitEntityLightsBasedOnPriority() { }

	private void OnLightEvent(LightRequestSignal lightSignal) { }

	private void ReportEnvironmentLightsFrustumBudget(ScriptableRenderContext context) { }

	private void Simulation_GameCreatedEvent(object sender, GameCreatedEventArgs e) { }

	private void Simulation_GamePresentationStartedEvent() { }

	private void Simulation_SimulationShutdownEvent(object sender, SimulationShutdownEventArgs e) { }

	private void TrackEntityLight(uint entityId, Light light) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs args) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs args) { }

	[Conditional("UNITY_EDITOR")]
	private void ValidateLightLimiter(Unit unit, List<LightLimitingComponent> lightLimiters) { }

}

