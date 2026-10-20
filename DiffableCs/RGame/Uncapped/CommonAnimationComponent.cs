namespace Uncapped;

public class CommonAnimationComponent : MonoBehaviour, IEventOwnerAnimationComponent, IInjectEventOwner, ITimePresenter, IInitializeHandler, IReleaseHandler, IInjectGameDependencies
{
	protected AnimancerComponent _animancer; //Field offset: 0x20
	protected IEventOwner _eventOwner; //Field offset: 0x28
	private SignalRouter _signalRouter; //Field offset: 0x30
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x38
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x40
	protected AnimationEventRunTime _activeRunTime; //Field offset: 0x48
	protected Dictionary<AnimationEventConfig, AnimationEventRunTime> _runTimeCache; //Field offset: 0x50
	protected bool _hasPendingTransition; //Field offset: 0x58

	public override AnimancerComponent Animancer
	{
		 get { } //Length: 5
	}

	private override AnimationEventRunTime Uncapped.IEventOwnerAnimationComponent.ActiveAnimation
	{
		private get { } //Length: 5
	}

	private override bool Uncapped.IEventOwnerAnimationComponent.IsActive
	{
		private get { } //Length: 156
	}

	public CommonAnimationComponent() { }

	public override void AnimancerTimelineEventTrigger(int labelID) { }

	public override AnimancerComponent get_Animancer() { }

	protected override bool HasPendingTransition(IEventRequirementMonitor eventRequirement) { }

	protected void OnApplicationQuit() { }

	protected override void PerformLifetimeInitialization() { }

	public override AnimationEventRunTime Play(IEventRequirementMonitor eventRequirement, AnimationEventConfig eventConfig, EventContext context) { }

	protected override void QueueTransition(IEventRequirementMonitor eventRequirement) { }

	private void ResetComponent() { }

	private override AnimationEventRunTime Uncapped.IEventOwnerAnimationComponent.get_ActiveAnimation() { }

	private override bool Uncapped.IEventOwnerAnimationComponent.get_IsActive() { }

	private override void Uncapped.IEventOwnerAnimationComponent.StopPlaying() { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.ITimePresenter.SetTimeScale(float timeScale) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

