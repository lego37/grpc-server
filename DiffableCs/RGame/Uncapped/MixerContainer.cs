namespace Uncapped;

[CreateAssetMenu(fileName = "MixerContainer", menuName = "Scriptable Objects/Sound/Containers/MixerContainer", order = 1)]
public class MixerContainer : AudioContainer
{
	public AudioMixer AudioMixer; //Field offset: 0x50
	public MixerSetting[] MixerSettings; //Field offset: 0x58
	[Tooltip("How should the mixer behave? TTLOnly will engage the mixer change for the TTL time. AddTTLToPlaybackLength will add TTL to playback length supplied from parent. PlaybackLengthOnly will engage the mixer for the total playback time.")]
	public MixerBehavior MixerBehavior; //Field offset: 0x60
	[Tooltip("How long (in seconds) to keep mixer changes. After time has elapsed, original values will be restored.")]
	public float MixerChangeTTL; //Field offset: 0x64
	[Tooltip("Is the Mixer setting reschedulable? Useful for extending mixer settings on events.")]
	public bool IsTTLReschedulable; //Field offset: 0x68

	public MixerContainer() { }

	public virtual AudioContainerState CreateAudioState(AudioManager audioManager, AudioSourceManager audioSourceManager) { }

	public virtual float PlayLengthUI() { }

}

