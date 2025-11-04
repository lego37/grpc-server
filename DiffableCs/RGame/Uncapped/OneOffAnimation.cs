namespace Uncapped;

[ExecuteAlways]
[RequireComponent(typeof(Animator))]
public class OneOffAnimation : MonoBehaviour
{
	[SerializeField]
	[Tooltip("The Animator component which this script controls")]
	private Animator _animator; //Field offset: 0x20
	[SerializeField]
	[Tooltip("The speed at which the animation plays (default 1)")]
	private float _speed; //Field offset: 0x28
	[SerializeField]
	[Tooltip("The animation that will be played")]
	private AnimationClip _clip; //Field offset: 0x30
	private PlayableGraph _graph; //Field offset: 0x38
	private AnimationClipPlayable _playable; //Field offset: 0x48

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

	public bool IsInitialized
	{
		 get { } //Length: 79
	}

	public bool StopOnDisable
	{
		 get { } //Length: 95
		 set { } //Length: 108
	}

	public OneOffAnimation() { }

	protected void Awake() { }

	public Animator get_Animator() { }

	public AnimationClip get_Clip() { }

	public bool get_IsInitialized() { }

	public bool get_StopOnDisable() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void Play() { }

	public void Play(AnimationClip clip) { }

	public void set_Animator(Animator value) { }

	public void set_Clip(AnimationClip value) { }

	public void set_StopOnDisable(bool value) { }

	public void SetTimeScale(float timeScale) { }

}

