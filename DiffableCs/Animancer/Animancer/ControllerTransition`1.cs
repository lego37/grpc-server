namespace Animancer;

public abstract class ControllerTransition : AnimancerTransition<TState>, IAnimationClipCollection, ICopyable<ControllerTransition`1<TState>>
{
	[SerializeField]
	private RuntimeAnimatorController _Controller; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Determines what each layer does when ControllerState.Stop is called.\n• If empty, all layers will reset to their default state.\n• If this array is smaller than the layer count, any additional layers will use the last value in this array.")]
	private ActionOnStop[] _ActionsOnStop; //Field offset: 0x0

	public ActionOnStop[] ActionsOnStop
	{
		 get { } //Length: 5
	}

	public RuntimeAnimatorController Controller
	{
		 get { } //Length: 5
	}

	public virtual bool IsValid
	{
		 get { } //Length: 202
	}

	public virtual object MainObject
	{
		 get { } //Length: 5
	}

	public virtual float MaximumDuration
	{
		 get { } //Length: 470
	}

	protected ControllerTransition`1() { }

	private override void Animancer.IAnimationClipCollection.GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public virtual void Apply(AnimancerState state) { }

	public override void CopyFrom(ControllerTransition<TState> copyFrom) { }

	public ActionOnStop[] get_ActionsOnStop() { }

	public RuntimeAnimatorController get_Controller() { }

	public virtual bool get_IsValid() { }

	public virtual object get_MainObject() { }

	public virtual float get_MaximumDuration() { }

	public static RuntimeAnimatorController op_Implicit(ControllerTransition<TState> transition) { }

}

