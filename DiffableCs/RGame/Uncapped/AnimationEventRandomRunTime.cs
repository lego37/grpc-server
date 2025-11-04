namespace Uncapped;

public class AnimationEventRandomRunTime : AnimationEventRunTime
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClipConfigRandom, Int32> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__7_0(ClipConfigRandom x) { }

	}

	private RandomCollection _randomCollection; //Field offset: 0x58
	private IClipConfig[] _refClips; //Field offset: 0x60
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"changeCBAdded", "state"}])]
	private ValueTuple<Boolean, AnimancerState>[] _existingStates; //Field offset: 0x68
	private int _activeIndex; //Field offset: 0x70
	private IEventOwnerAnimationComponent _animComp; //Field offset: 0x78
	private ClipSelectionRandom _config; //Field offset: 0x80
	private Action _cachedChangeAnimationCallback; //Field offset: 0x88

	public virtual bool Active
	{
		 get { } //Length: 83
	}

	public virtual BaseClipConfig ActiveClip
	{
		 get { } //Length: 160
	}

	public virtual AnimancerState State
	{
		 get { } //Length: 46
	}

	public virtual ITransition Transition
	{
		 get { } //Length: 100
	}

	public AnimationEventRandomRunTime(EventContext eventContext, AnimationEventConfig config, AnimancerComponent animancer, IEventOwnerAnimationComponent animComp) { }

	private void ChangeAnimation() { }

	private void EnsureCachedAction() { }

	public virtual bool get_Active() { }

	public virtual BaseClipConfig get_ActiveClip() { }

	public virtual AnimancerState get_State() { }

	public virtual ITransition get_Transition() { }

	protected virtual void OnExit() { }

	protected virtual void OnPlay() { }

	protected virtual void OnRelease() { }

	private void PlayInternal(bool continuation) { }

}

