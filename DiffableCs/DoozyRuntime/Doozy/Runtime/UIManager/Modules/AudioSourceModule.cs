namespace Doozy.Runtime.UIManager.Modules;

[AddComponentMenu("Mody/AudioSource Module")]
public class AudioSourceModule : ModyModule
{
	public const string k_DefaultModuleName = "AudioSource"; //Field offset: 0x0
	public AudioSource Source; //Field offset: 0x38
	public SimpleModyAction Play; //Field offset: 0x40
	public SimpleModyAction Stop; //Field offset: 0x48
	public SimpleModyAction Mute; //Field offset: 0x50
	public SimpleModyAction Unmute; //Field offset: 0x58
	public SimpleModyAction Pause; //Field offset: 0x60
	public SimpleModyAction Unpause; //Field offset: 0x68

	public bool hasSource
	{
		 get { } //Length: 202
	}

	public AudioSourceModule() { }

	public AudioSourceModule(AudioSource audioSource) { }

	public AudioSourceModule(string moduleName, AudioSource audioSource) { }

	public AudioSourceModule(string moduleName) { }

	public void ExecutePauseSource() { }

	public void ExecuteSourceMute() { }

	public void ExecuteSourcePlay() { }

	public void ExecuteSourceStop() { }

	public void ExecuteSourceUnmute() { }

	public void ExecuteSourceUnpause() { }

	public bool get_hasSource() { }

	protected virtual void SetupActions() { }

}

