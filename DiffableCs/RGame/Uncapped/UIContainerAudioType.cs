namespace Uncapped;

public class UIContainerAudioType : IntegerElement<UIContainerAudioType, UIContainerAudioTable>
{
	public string Name; //Field offset: 0x18
	public AudioContainer OnShowAudio; //Field offset: 0x20
	public AudioContainer OnVisibleAudio; //Field offset: 0x28

	public UIContainerAudioType() { }

	public virtual string GetName() { }

}

