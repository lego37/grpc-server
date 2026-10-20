namespace Animancer;

public abstract class ManualMixerTransition : AnimancerTransition<TMixer>, IMotion, IAnimationClipCollection, ICopyable<ManualMixerTransition`1<TMixer>>
{
	public const string AnimationsField = "_Animations"; //Field offset: 0x0
	public const string SpeedsField = "_Speeds"; //Field offset: 0x0
	public const string SynchronizeChildrenField = "_SynchronizeChildren"; //Field offset: 0x0
	[SerializeField]
	[Tooltip("How fast the animation will play, e.g:\n• 0x = paused\n• 1x = normal speed\n• -2x = double speed backwards\n• Disabled = keep previous speed\n• Middle Click = reset to default value")]
	private float _Speed; //Field offset: 0x0
	[FormerlySerializedAs("_States")]
	[FormerlySerializedAs("_Clips")]
	[SerializeField]
	private Object[] _Animations; //Field offset: 0x0
	[SerializeField]
	private Single[] _Speeds; //Field offset: 0x0
	[SerializeField]
	private Boolean[] _SynchronizeChildren; //Field offset: 0x0

	public Object[] Animations
	{
		 get { } //Length: 5
	}

	public override float AverageAngularSpeed
	{
		 get { } //Length: 503
	}

	public override Vector3 AverageVelocity
	{
		 get { } //Length: 876
	}

	public bool HasSpeeds
	{
		 get { } //Length: 48
	}

	public virtual bool IsLooping
	{
		 get { } //Length: 367
	}

	public virtual bool IsValid
	{
		 get { } //Length: 323
	}

	public virtual float MaximumDuration
	{
		 get { } //Length: 480
	}

	public virtual float Speed
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Single[] Speeds
	{
		 get { } //Length: 5
	}

	public Boolean[] SynchronizeChildren
	{
		 get { } //Length: 5
	}

	protected ManualMixerTransition`1() { }

	private override void Animancer.IAnimationClipCollection.GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public virtual void Apply(AnimancerState state) { }

	public override void CopyFrom(ManualMixerTransition<TMixer> copyFrom) { }

	public Object[] get_Animations() { }

	public override float get_AverageAngularSpeed() { }

	public override Vector3 get_AverageVelocity() { }

	public bool get_HasSpeeds() { }

	public virtual bool get_IsLooping() { }

	public virtual bool get_IsValid() { }

	public virtual float get_MaximumDuration() { }

	public virtual float get_Speed() { }

	public Single[] get_Speeds() { }

	public Boolean[] get_SynchronizeChildren() { }

	public override void InitializeState() { }

	public virtual void set_Speed(float value) { }

}

