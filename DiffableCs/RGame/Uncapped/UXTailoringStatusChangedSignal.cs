namespace Uncapped;

public struct UXTailoringStatusChangedSignal
{
	public TailoredUXManager TailoredUXManager; //Field offset: 0x0
	public UXTailoringType TypeEvaluted; //Field offset: 0x8
	public bool Status; //Field offset: 0xC

	public UXTailoringStatusChangedSignal(TailoredUXManager manager, UXTailoringType typeEvaluated, bool newStatus) { }

}

