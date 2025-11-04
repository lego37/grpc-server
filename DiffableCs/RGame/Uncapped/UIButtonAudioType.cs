namespace Uncapped;

public class UIButtonAudioType : IntegerElement<UIButtonAudioType, UIButtonAudioTable>
{
	public string Name; //Field offset: 0x18
	public AudioContainer ClickAudio; //Field offset: 0x20
	public AudioContainer HighlightAudio; //Field offset: 0x28
	public AudioContainer HighlightUninteractableAudio; //Field offset: 0x30

	public UIButtonAudioType() { }

	public virtual string GetName() { }

}

