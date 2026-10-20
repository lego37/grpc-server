namespace Uncapped.Systems;

public class LightSystem : ILateUpdateGameSystem, IGameplaySystem
{
	private struct ActiveLight
	{
		public Light Light; //Field offset: 0x0
		public Nullable<Single> TimeLeft; //Field offset: 0x8
		public uint OwnerId; //Field offset: 0x10

	}

	private const int MaxExpectedLightSignals = 2048; //Field offset: 0x0
	private List<ValidatedLightSignal> _lightSignals; //Field offset: 0x10
	private List<ActiveLight> _activeLights; //Field offset: 0x18
	private Simulation _simulation; //Field offset: 0x20
	private IPresentationTime _presentationTime; //Field offset: 0x28

	public LightSystem(IGameDependenciesProvider dependencies) { }

	public override void LateUpdate() { }

	private void OnLightEvent(ValidatedLightSignal lightSignal) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

}

