namespace Uncapped;

public abstract class AnimationEventRunTime : Key, IUpdatable, IListItem
{
	private sealed class AnimationEventLabelDelegate : MulticastDelegate
	{

		public AnimationEventLabelDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int n, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(int n) { }

	}

	private class MaskFadeState : Key, IUpdatable, IListItem
	{
		public AnimationMaskFadeProperties Data; //Field offset: 0x18
		public IGameDependenciesProvider Dependencies; //Field offset: 0x20
		public AnimationEventRunTime OwningRuntime; //Field offset: 0x28
		public AnimancerState AnimancerState; //Field offset: 0x30
		public IEventRequirementMonitor TriggeredBy; //Field offset: 0x38
		public float TransitionState; //Field offset: 0x40

		public MaskFadeState() { }

		public override void Update() { }

	}

	[CompilerGenerated]
	private IEventRequirementMonitor <TriggeredBy>k__BackingField; //Field offset: 0x18
	protected AnimationEventConfig _configRef; //Field offset: 0x20
	protected IEventOwner _eventOwner; //Field offset: 0x28
	protected AnimancerComponent _animancerComponent; //Field offset: 0x30
	private MaskFadeState _maskFadeState; //Field offset: 0x38
	private IUpdatable _mixerTween; //Field offset: 0x40
	private CullAnimationProperties _activeCullMode; //Field offset: 0x48
	private bool _hasInterrupteePendingRetrigger; //Field offset: 0x50

	public abstract bool Active
	{
		 get { } //Length: 0
	}

	public abstract BaseClipConfig ActiveClip
	{
		 get { } //Length: 0
	}

	public AnimationEventConfig Config
	{
		 get { } //Length: 5
	}

	private bool NeedPreUpdating
	{
		private get { } //Length: 52
	}

	public abstract AnimancerState State
	{
		 get { } //Length: 0
	}

	public abstract ITransition Transition
	{
		 get { } //Length: 0
	}

	public private IEventRequirementMonitor TriggeredBy
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected AnimationEventRunTime(AnimancerComponent animancer, AnimationEventConfig config, EventContext eventContext) { }

	public void Exit(int nextClipLayer) { }

	public abstract bool get_Active() { }

	public abstract BaseClipConfig get_ActiveClip() { }

	public AnimationEventConfig get_Config() { }

	private bool get_NeedPreUpdating() { }

	public abstract AnimancerState get_State() { }

	public abstract ITransition get_Transition() { }

	[CompilerGenerated]
	public IEventRequirementMonitor get_TriggeredBy() { }

	public IUpdatable GetMixer(IAnimationProperty forProperty) { }

	public bool GetStaticProperty(out T outProp) { }

	protected abstract void OnExit() { }

	protected override void OnPlay() { }

	protected abstract void OnRelease() { }

	public void Play(IEventRequirementMonitor trigger) { }

	protected AnimancerState PlayInternal(IClipConfig choosenClip, AnimancerState existingState, AnimancerComponent animancer, IEventOwnerAnimationComponent animationComponent, bool continuation) { }

	public void Release() { }

	[CompilerGenerated]
	private void set_TriggeredBy(IEventRequirementMonitor value) { }

	public void SetHasInterruptee() { }

	public override void Update() { }

	[Conditional("UNITY_EDITOR")]
	private void ValidateTweenType(IAnimationProperty forProperty) { }

}

