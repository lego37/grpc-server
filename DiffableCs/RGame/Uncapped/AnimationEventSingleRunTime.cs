namespace Uncapped;

public class AnimationEventSingleRunTime : AnimationEventRunTime
{
	private IClipConfig _clipToPlay; //Field offset: 0x58
	private AnimancerState _existingState; //Field offset: 0x60
	private IEventOwnerAnimationComponent _animComp; //Field offset: 0x68

	public virtual bool Active
	{
		 get { } //Length: 33
	}

	public virtual BaseClipConfig ActiveClip
	{
		 get { } //Length: 131
	}

	public virtual AnimancerState State
	{
		 get { } //Length: 5
	}

	public virtual ITransition Transition
	{
		 get { } //Length: 75
	}

	public AnimationEventSingleRunTime(EventContext eventContext, AnimationEventConfig config, AnimancerComponent animancer, IEventOwnerAnimationComponent animationComp) { }

	public virtual bool get_Active() { }

	public virtual BaseClipConfig get_ActiveClip() { }

	public virtual AnimancerState get_State() { }

	public virtual ITransition get_Transition() { }

	protected virtual void OnExit() { }

	protected virtual void OnPlay() { }

	protected virtual void OnRelease() { }

}

