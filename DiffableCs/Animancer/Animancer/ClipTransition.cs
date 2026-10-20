namespace Animancer;

public class ClipTransition : AnimancerTransition<ClipState>, ITransition, ITransition<ClipState>, ITransition, IHasKey, IPolymorphic, IMotion, IAnimationClipCollection, ICopyable<ClipTransition>
{
	public const string ClipFieldName = "_Clip"; //Field offset: 0x0
	[SerializeField]
	[Tooltip("The animation to play")]
	private AnimationClip _Clip; //Field offset: 0x38
	[SerializeField]
	[Tooltip("How fast the animation will play, e.g:\n• 0x = paused\n• 1x = normal speed\n• -2x = double speed backwards\n• Disabled = keep previous speed\n• Middle Click = reset to default value")]
	private float _Speed; //Field offset: 0x40
	[SerializeField]
	[Tooltip("• Enabled = use FadeMode.FromStart and always restart at this time.\n• Disabled = use FadeMode.FixedSpeed and continue from the current time if already playing.\n• x = Normalized, s = Seconds, f = Frame")]
	private float _NormalizedStartTime; //Field offset: 0x44

	public override float AverageAngularSpeed
	{
		 get { } //Length: 294
	}

	public override Vector3 AverageVelocity
	{
		 get { } //Length: 338
	}

	public AnimationClip Clip
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public virtual FadeMode FadeMode
	{
		 get { } //Length: 36
	}

	public virtual bool IsLooping
	{
		 get { } //Length: 293
	}

	public virtual bool IsValid
	{
		 get { } //Length: 298
	}

	public virtual object Key
	{
		 get { } //Length: 5
	}

	public override float Length
	{
		 get { } //Length: 297
	}

	public virtual object MainObject
	{
		 get { } //Length: 5
	}

	public virtual float MaximumDuration
	{
		 get { } //Length: 294
	}

	public virtual float NormalizedStartTime
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public virtual float Speed
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public ClipTransition() { }

	public virtual void Apply(AnimancerState state) { }

	public override void CopyFrom(ClipTransition copyFrom) { }

	public virtual ClipState CreateState() { }

	public override void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public override float get_AverageAngularSpeed() { }

	public override Vector3 get_AverageVelocity() { }

	public AnimationClip get_Clip() { }

	public virtual FadeMode get_FadeMode() { }

	public virtual bool get_IsLooping() { }

	public virtual bool get_IsValid() { }

	public virtual object get_Key() { }

	public override float get_Length() { }

	public virtual object get_MainObject() { }

	public virtual float get_MaximumDuration() { }

	public virtual float get_NormalizedStartTime() { }

	public virtual float get_Speed() { }

	public void set_Clip(AnimationClip value) { }

	public virtual void set_NormalizedStartTime(float value) { }

	public virtual void set_Speed(float value) { }

}

