namespace Uncapped.UI;

public class UIAudioEventConfig : IUIEventConfig
{
	[SerializeField]
	private AudioContainer _audioContainer; //Field offset: 0x10
	[SerializeField]
	private AudioChannelType _audioChannelType; //Field offset: 0x18
	[SerializeField]
	private SoundEventType _soundEventType; //Field offset: 0x1C

	public UIAudioEventConfig() { }

	public void Play(IAudioManager audioManager, AudioOwner audioOwner = null) { }

	private override void Uncapped.UI.IUIEventConfig.Trigger(UIEventContextData eventContext) { }

	private bool ValidAudioChannelType() { }

}

