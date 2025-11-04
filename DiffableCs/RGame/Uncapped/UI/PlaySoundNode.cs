namespace Uncapped.UI;

[NodyMenuPath("RGame", "PlaySoundNode")]
public sealed class PlaySoundNode : SimpleNode, IInjectMenuDependencies
{
	[SerializeField]
	private IntKey<PlaySoundNodeAudioType> _audioKey; //Field offset: 0xB0
	[SerializeField]
	private AudioChannelType _channelType; //Field offset: 0xB4
	[SerializeField]
	private SoundEventType _eventType; //Field offset: 0xB8
	private IAudioManager _audioManager; //Field offset: 0xC0
	private FlowPort _fromPort; //Field offset: 0xC8
	private FlowNode _fromNode; //Field offset: 0xD0

	public IntKey<PlaySoundNodeAudioType> AudioKey
	{
		 get { } //Length: 7
	}

	public PlaySoundNode() { }

	public IntKey<PlaySoundNodeAudioType> get_AudioKey() { }

	public void GoBack() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	private void Play(AudioContainer audioContainer) { }

	public virtual string ToString() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

