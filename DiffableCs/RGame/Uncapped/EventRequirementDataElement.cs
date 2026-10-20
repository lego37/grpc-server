namespace Uncapped;

public class EventRequirementDataElement : IntegerElement<EventRequirementDataElement, EventRequirementDataTable>
{
	public string Name; //Field offset: 0x18
	[SerializeReference]
	public IEvent EventConfig; //Field offset: 0x20

	public EventRequirementDataElement() { }

	public virtual string GetName() { }

}

