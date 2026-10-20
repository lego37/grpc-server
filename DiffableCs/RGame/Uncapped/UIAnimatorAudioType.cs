namespace Uncapped;

public class UIAnimatorAudioType : IntegerElement<UIAnimatorAudioType, UIAnimatorAudioTable>
{
	public string Name; //Field offset: 0x18
	public AudioContainer OnPlayForward; //Field offset: 0x20
	public AudioContainer OnPlayReverse; //Field offset: 0x28
	public AudioContainer OnLoop; //Field offset: 0x30

	public UIAnimatorAudioType() { }

	public virtual string GetName() { }

}

