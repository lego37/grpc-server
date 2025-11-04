namespace Animancer;

[AddComponentMenu("Animancer/Animancer Component")]
[DefaultExecutionOrder(-5000)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/AnimancerComponent")]
public class AnimancerComponent : MonoBehaviour, IAnimancerComponent, IEnumerator, IAnimationClipSource, IAnimationClipCollection
{
	internal enum DisableAction
	{
		Stop = 0,
		Pause = 1,
		Continue = 2,
		Reset = 3,
		Destroy = 4,
	}

	public const int DefaultExecutionOrder = -5000; //Field offset: 0x0
	[SerializeField]
	[Tooltip("The Animator component which this script controls")]
	private Animator _Animator; //Field offset: 0x20
	private AnimancerPlayable _Playable; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Determines what happens when this component is disabled or its GameObject becomes inactive (i.e. in OnDisable):\n• Stop all animations\n• Pause all animations\n• Continue playing\n• Reset to the original values\n• Destroy all layers and states")]
	private DisableAction _ActionOnDisable; //Field offset: 0x30

	public DisableAction ActionOnDisable
	{
		 get { } //Length: 5
	}

	private override bool Animancer.IAnimancerComponent.ResetOnDisable
	{
		private get { } //Length: 8
	}

	public override Animator Animator
	{
		 get { } //Length: 5
		 set { } //Length: 345
	}

	public override bool IsPlayableInitialized
	{
		 get { } //Length: 100
	}

	public LayerList Layers
	{
		 get { } //Length: 30
	}

	public override AnimancerPlayable Playable
	{
		 get { } //Length: 317
	}

	public StateDictionary States
	{
		 get { } //Length: 30
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 3
	}

	public override AnimatorUpdateMode UpdateMode
	{
		 get { } //Length: 90
		 set { } //Length: 293
	}

	public AnimancerComponent() { }

	private override bool Animancer.IAnimancerComponent.get_enabled() { }

	private override GameObject Animancer.IAnimancerComponent.get_gameObject() { }

	private override bool Animancer.IAnimancerComponent.get_ResetOnDisable() { }

	public void Evaluate(float deltaTime) { }

	public void Evaluate() { }

	public override void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public DisableAction get_ActionOnDisable() { }

	public override Animator get_Animator() { }

	public override bool get_IsPlayableInitialized() { }

	public LayerList get_Layers() { }

	public override AnimancerPlayable get_Playable() { }

	public StateDictionary get_States() { }

	public override AnimatorUpdateMode get_UpdateMode() { }

	public override void GetAnimationClips(List<AnimationClip> clips) { }

	public override object GetKey(AnimationClip clip) { }

	public void InitializePlayable() { }

	public void InitializePlayable(AnimancerPlayable playable) { }

	public bool IsPlaying(AnimationClip clip) { }

	public bool IsPlaying(IHasKey hasKey) { }

	public bool IsPlaying(object key) { }

	public bool IsPlaying() { }

	public bool IsPlayingClip(AnimationClip clip) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnInitializePlayable() { }

	public static AnimancerLayer op_Implicit(AnimancerComponent animancer) { }

	public static AnimancerPlayable op_Implicit(AnimancerComponent animancer) { }

	public AnimancerState Play(AnimancerState state, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState Play(AnimationClip clip) { }

	public AnimancerState Play(ITransition transition, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState Play(ITransition transition) { }

	public AnimancerState Play(AnimationClip clip, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState Play(AnimancerState state) { }

	public override void set_Animator(Animator value) { }

	public override void set_UpdateMode(AnimatorUpdateMode value) { }

	public AnimancerState Stop(IHasKey hasKey) { }

	public AnimancerState Stop(object key) { }

	public AnimancerState Stop(AnimationClip clip) { }

	public void Stop() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override bool System.Collections.IEnumerator.MoveNext() { }

	private override void System.Collections.IEnumerator.Reset() { }

	public bool TryGetAnimator() { }

	public AnimancerState TryPlay(object key) { }

	public AnimancerState TryPlay(object key, float fadeDuration, FadeMode mode = 0) { }

}

