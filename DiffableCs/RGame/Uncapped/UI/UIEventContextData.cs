namespace Uncapped.UI;

public struct UIEventContextData
{
	public SignalRouter SignalRouter; //Field offset: 0x0
	public AudioOwner AudioOwner; //Field offset: 0x8

	public UIEventContextData(SignalRouter signalRouter, AudioOwner audioOwner = null) { }

}

