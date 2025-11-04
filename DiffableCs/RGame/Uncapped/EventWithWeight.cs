namespace Uncapped;

public class EventWithWeight : WeightedData
{
	[SerializeReference]
	public IUnitEventData Event; //Field offset: 0x18

	public EventWithWeight() { }

}

