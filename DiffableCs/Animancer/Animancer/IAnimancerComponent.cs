namespace Animancer;

public interface IAnimancerComponent
{

	public Animator Animator
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool enabled
	{
		 get { } //Length: 0
	}

	public GameObject gameObject
	{
		 get { } //Length: 0
	}

	public bool IsPlayableInitialized
	{
		 get { } //Length: 0
	}

	public AnimancerPlayable Playable
	{
		 get { } //Length: 0
	}

	public bool ResetOnDisable
	{
		 get { } //Length: 0
	}

	public AnimatorUpdateMode UpdateMode
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Animator get_Animator() { }

	public bool get_enabled() { }

	public GameObject get_gameObject() { }

	public bool get_IsPlayableInitialized() { }

	public AnimancerPlayable get_Playable() { }

	public bool get_ResetOnDisable() { }

	public AnimatorUpdateMode get_UpdateMode() { }

	public object GetKey(AnimationClip clip) { }

	public void set_Animator(Animator value) { }

	public void set_UpdateMode(AnimatorUpdateMode value) { }

}

