namespace Animancer;

public class ClipState : AnimancerState
{
	internal interface ITransition : ITransition<ClipState>, ITransition, IHasKey, IPolymorphic
	{

	}

	private AnimationClip _Clip; //Field offset: 0x80

	public virtual bool ApplyAnimatorIK
	{
		 get { } //Length: 253
		 set { } //Length: 194
	}

	public virtual bool ApplyFootIK
	{
		 get { } //Length: 253
		 set { } //Length: 194
	}

	public virtual Vector3 AverageVelocity
	{
		 get { } //Length: 141
	}

	public virtual AnimationClip Clip
	{
		 get { } //Length: 8
		 set { } //Length: 84
	}

	public virtual bool IsLooping
	{
		 get { } //Length: 93
	}

	public virtual float Length
	{
		 get { } //Length: 93
	}

	public virtual object MainObject
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ClipState(AnimationClip clip) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	protected virtual void CreatePlayable(out Playable playable) { }

	public virtual void Destroy() { }

	public virtual bool get_ApplyAnimatorIK() { }

	public virtual bool get_ApplyFootIK() { }

	public virtual Vector3 get_AverageVelocity() { }

	public virtual AnimationClip get_Clip() { }

	public virtual bool get_IsLooping() { }

	public virtual float get_Length() { }

	public virtual object get_MainObject() { }

	public virtual void set_ApplyAnimatorIK(bool value) { }

	public virtual void set_ApplyFootIK(bool value) { }

	public virtual void set_Clip(AnimationClip value) { }

	public virtual void set_MainObject(object value) { }

}

