namespace Animancer;

[AddComponentMenu("Animancer/Solo Animation")]
[DefaultExecutionOrder(-5000)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/SoloAnimation")]
public class SoloAnimation : MonoBehaviour, IAnimationClipSource
{
	public const int DefaultExecutionOrder = -5000; //Field offset: 0x0
	[SerializeField]
	[Tooltip("The Animator component which this script controls")]
	private Animator _Animator; //Field offset: 0x20
	[SerializeField]
	[Tooltip("The animation that will be played")]
	private AnimationClip _Clip; //Field offset: 0x28
	private PlayableGraph _Graph; //Field offset: 0x30
	private AnimationClipPlayable _Playable; //Field offset: 0x40
	private bool _IsPlaying; //Field offset: 0x50
	[SerializeField]
	[Tooltip("The speed at which the animation plays (default 1)")]
	private float _Speed; //Field offset: 0x54
	[SerializeField]
	[Tooltip("Determines whether Foot IK will be applied to the model (if it is Humanoid)")]
	private bool _FootIK; //Field offset: 0x58

	public Animator Animator
	{
		 get { } //Length: 5
		 set { } //Length: 176
	}

	public AnimationClip Clip
	{
		 get { } //Length: 5
		 set { } //Length: 196
	}

	public bool FootIK
	{
		 get { } //Length: 5
		 set { } //Length: 97
	}

	public bool IsInitialized
	{
		 get { } //Length: 79
	}

	public bool IsPlaying
	{
		 get { } //Length: 5
		 set { } //Length: 344
	}

	public float NormalizedTime
	{
		 get { } //Length: 120
		 set { } //Length: 132
	}

	public float Speed
	{
		 get { } //Length: 6
		 set { } //Length: 125
	}

	public bool StopOnDisable
	{
		 get { } //Length: 95
		 set { } //Length: 108
	}

	public float Time
	{
		 get { } //Length: 267
		 set { } //Length: 121
	}

	public SoloAnimation() { }

	public Animator get_Animator() { }

	public AnimationClip get_Clip() { }

	public bool get_FootIK() { }

	public bool get_IsInitialized() { }

	public bool get_IsPlaying() { }

	public float get_NormalizedTime() { }

	public float get_Speed() { }

	public bool get_StopOnDisable() { }

	public float get_Time() { }

	public override void GetAnimationClips(List<AnimationClip> clips) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void Play() { }

	public void Play(AnimationClip clip) { }

	public void set_Animator(Animator value) { }

	public void set_Clip(AnimationClip value) { }

	public void set_FootIK(bool value) { }

	public void set_IsPlaying(bool value) { }

	public void set_NormalizedTime(float value) { }

	public void set_Speed(float value) { }

	public void set_StopOnDisable(bool value) { }

	public void set_Time(float value) { }

	protected override void Update() { }

}

