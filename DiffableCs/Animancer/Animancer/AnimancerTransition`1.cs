namespace Animancer;

public abstract class AnimancerTransition : ITransition<TState>, ITransition, IHasKey, IPolymorphic, ITransitionDetailed, ITransitionWithEvents, IHasEvents, ICopyable<AnimancerTransition`1<TState>>
{
	[SerializeField]
	[Tooltip("The amount of time the transition will take, e.g:\n• 0s = Instant\n• 0.25s = quarter of a second (Default)\n• 0.25x = quarter of the animation length\n• x = Normalized, s = Seconds, f = Frame\n• Middle Click = reset to default value")]
	private float _FadeDuration; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Events which will be triggered as the animation plays")]
	private Serializable _Events; //Field offset: 0x0
	[CompilerGenerated]
	private AnimancerState <BaseState>k__BackingField; //Field offset: 0x0
	private TState _State; //Field offset: 0x0
	[CompilerGenerated]
	private readonly object <MainObject>k__BackingField; //Field offset: 0x0

	public private AnimancerState BaseState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override Sequence Events
	{
		 get { } //Length: 171
	}

	public override float FadeDuration
	{
		 get { } //Length: 6
		 set { } //Length: 126
	}

	public override FadeMode FadeMode
	{
		 get { } //Length: 3
	}

	public override bool IsLooping
	{
		 get { } //Length: 3
	}

	public override bool IsValid
	{
		 get { } //Length: 3
	}

	public override object Key
	{
		 get { } //Length: 4
	}

	public override object MainObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public abstract float MaximumDuration
	{
		 get { } //Length: 0
	}

	public override string Name
	{
		 get { } //Length: 228
	}

	public override float NormalizedStartTime
	{
		 get { } //Length: 9
		 set { } //Length: 3
	}

	public override Serializable SerializedEvents
	{
		 get { } //Length: 5
	}

	public override float Speed
	{
		 get { } //Length: 9
		 set { } //Length: 3
	}

	public override TState State
	{
		 get { } //Length: 288
		 set { } //Length: 170
	}

	protected AnimancerTransition`1() { }

	private override AnimancerState Animancer.ITransition.CreateState() { }

	public override void Apply(AnimancerState state) { }

	public static void ApplyDetails(AnimancerState state, float speed, float normalizedStartTime) { }

	public override void CopyFrom(AnimancerTransition<TState> copyFrom) { }

	public abstract TState CreateState() { }

	[CompilerGenerated]
	public AnimancerState get_BaseState() { }

	public override Sequence get_Events() { }

	public override float get_FadeDuration() { }

	public override FadeMode get_FadeMode() { }

	public override bool get_IsLooping() { }

	public override bool get_IsValid() { }

	public override object get_Key() { }

	[CompilerGenerated]
	public override object get_MainObject() { }

	public abstract float get_MaximumDuration() { }

	public override string get_Name() { }

	public override float get_NormalizedStartTime() { }

	public override Serializable get_SerializedEvents() { }

	public override float get_Speed() { }

	public override TState get_State() { }

	[CompilerGenerated]
	private void set_BaseState(AnimancerState value) { }

	public void set_FadeDuration(float value) { }

	public override void set_NormalizedStartTime(float value) { }

	public override void set_Speed(float value) { }

	protected void set_State(TState value) { }

	public virtual string ToString() { }

}

