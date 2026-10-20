namespace Uncapped;

public class PlaySoundNodeAudioType : IntegerElement<PlaySoundNodeAudioType, PlaySoundNodeAudioTable>
{
	public string Name; //Field offset: 0x18
	public AudioContainer OnForwardAudio; //Field offset: 0x20
	public AudioContainer OnBackAudio; //Field offset: 0x28

	public PlaySoundNodeAudioType() { }

	public virtual string GetName() { }

}

