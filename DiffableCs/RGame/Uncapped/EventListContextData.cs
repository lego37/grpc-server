namespace Uncapped;

public class EventListContextData : IContextData
{
	public IUnitEventData[] Events; //Field offset: 0x10

	public EventListContextData() { }

	public static EventListContextData Create(IUnitEventData[] reference) { }

	private override void Uncapped.IContextData.Release() { }

}

