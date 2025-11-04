namespace Doozy.Runtime.UIManager.Audio;

[AddComponentMenu("UI/Containers/Addons/UIContainer Audio")]
public class UIContainerAudio : BaseUIContainerAnimator
{
	[SerializeField]
	private AudioSource AudioSource; //Field offset: 0x58
	[SerializeField]
	private AudioClip ShowAudioClip; //Field offset: 0x60
	[SerializeField]
	private AudioClip HideAudioClip; //Field offset: 0x68

	public AudioSource audioSource
	{
		 get { } //Length: 5
	}

	public bool hasAudioSource
	{
		 get { } //Length: 202
	}

	public AudioClip hideAudioClip
	{
		 get { } //Length: 5
	}

	public AudioClip showAudioClip
	{
		 get { } //Length: 5
	}

	public UIContainerAudio() { }

	public AudioSource get_audioSource() { }

	public bool get_hasAudioSource() { }

	public AudioClip get_hideAudioClip() { }

	public AudioClip get_showAudioClip() { }

	public virtual void Hide() { }

	public virtual void InstantHide() { }

	public virtual void InstantShow() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void ReverseHide() { }

	public virtual void ReverseShow() { }

	public virtual List<Heartbeat> SetHeartbeat() { }

	public virtual void Show() { }

	public virtual void StopAllReactions() { }

	public virtual void UpdateSettings() { }

}

