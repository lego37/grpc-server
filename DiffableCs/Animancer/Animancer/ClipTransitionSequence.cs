namespace Animancer;

public class ClipTransitionSequence : ClipTransition, ISerializationCallbackReceiver, ICopyable<ClipTransitionSequence>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public ClipTransition next; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal void <UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize>b__0() { }

	}

	[SerializeField]
	[Tooltip("The other transitions to play in order after the first one.")]
	private ClipTransition[] _Others; //Field offset: 0x48
	private Action _OnEnd; //Field offset: 0x50

	public virtual float AverageAngularSpeed
	{
		 get { } //Length: 535
	}

	public virtual Vector3 AverageVelocity
	{
		 get { } //Length: 781
	}

	public AnimancerEvent EndEvent
	{
		 get { } //Length: 132
		 set { } //Length: 199
	}

	public virtual bool IsLooping
	{
		 get { } //Length: 379
	}

	public virtual bool IsValid
	{
		 get { } //Length: 402
	}

	public ClipTransition LastTransition
	{
		 get { } //Length: 61
	}

	public virtual float Length
	{
		 get { } //Length: 149
	}

	public virtual float MaximumDuration
	{
		 get { } //Length: 149
	}

	public ClipTransition[] Others
	{
		 get { } //Length: 5
	}

	public ClipTransitionSequence() { }

	[CompilerGenerated]
	private void <Apply>b__8_0() { }

	private static void AddEvent(ClipTransition transition, float time, Action callback) { }

	public void AddEvent(float time, bool normalized, Action callback) { }

	public virtual void Apply(AnimancerState state) { }

	public override void CopyFrom(ClipTransitionSequence copyFrom) { }

	public virtual void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public virtual float get_AverageAngularSpeed() { }

	public virtual Vector3 get_AverageVelocity() { }

	public AnimancerEvent get_EndEvent() { }

	public virtual bool get_IsLooping() { }

	public virtual bool get_IsValid() { }

	public ClipTransition get_LastTransition() { }

	public virtual float get_Length() { }

	public virtual float get_MaximumDuration() { }

	public ClipTransition[] get_Others() { }

	public void set_EndEvent(AnimancerEvent value) { }

	private static bool TryAddEvent(ClipTransition transition, float length, ref float time, Action callback) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

