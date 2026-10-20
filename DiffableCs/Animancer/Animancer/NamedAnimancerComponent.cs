namespace Animancer;

[AddComponentMenu("Animancer/Named Animancer Component")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/NamedAnimancerComponent")]
public class NamedAnimancerComponent : AnimancerComponent
{
	[SerializeField]
	[Tooltip("If true, the 'Default Animation' will be automatically played by OnEnable")]
	private bool _PlayAutomatically; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Animations in this array will be automatically registered by Awake as states that can be retrieved using their name")]
	private AnimationClip[] _Animations; //Field offset: 0x40

	public AnimationClip[] Animations
	{
		 get { } //Length: 5
		 set { } //Length: 126
	}

	public AnimationClip DefaultAnimation
	{
		 get { } //Length: 82
		 set { } //Length: 231
	}

	public bool PlayAutomatically
	{
		 get { } //Length: 5
	}

	public NamedAnimancerComponent() { }

	protected override void Awake() { }

	public virtual void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public AnimationClip[] get_Animations() { }

	public AnimationClip get_DefaultAnimation() { }

	public bool get_PlayAutomatically() { }

	public virtual object GetKey(AnimationClip clip) { }

	protected virtual void OnEnable() { }

	public void set_Animations(AnimationClip[] value) { }

	public void set_DefaultAnimation(AnimationClip value) { }

}

