namespace Uncapped;

public class EventTriggerLabelSetIDContextData : IContextData
{
	public CachedLabel<PresentationLabelType> CurrentLabelOverride; //Field offset: 0x10

	public EventTriggerLabelSetIDContextData() { }

	private override void Uncapped.IContextData.Release() { }

}

