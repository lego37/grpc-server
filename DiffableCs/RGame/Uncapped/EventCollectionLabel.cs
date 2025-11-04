namespace Uncapped;

public class EventCollectionLabel : IntegerElement<EventCollectionLabel, EventCollectionLabelTable>
{
	public string Name; //Field offset: 0x18

	public EventCollectionLabel() { }

	public virtual string GetName() { }

}

