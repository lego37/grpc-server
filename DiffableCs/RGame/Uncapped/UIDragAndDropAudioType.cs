namespace Uncapped;

public class UIDragAndDropAudioType : IntegerElement<UIDragAndDropAudioType, UIDragAndDropAudioTable>
{
	public string Name; //Field offset: 0x18
	public AudioContainer OnDragStartAudio; //Field offset: 0x20
	public AudioContainer OnDragAndDropCompleteAudio; //Field offset: 0x28
	public AudioContainer OnDragCancelAudio; //Field offset: 0x30

	public UIDragAndDropAudioType() { }

	public virtual string GetName() { }

}

