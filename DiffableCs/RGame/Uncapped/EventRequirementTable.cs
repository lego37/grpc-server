namespace Uncapped;

[CreateAssetMenu(fileName = "EventRequirementTable", menuName = "Scriptable Objects/Tables/Event Requirement Table", order = 1)]
public class EventRequirementTable : IntTable<EventRequirementElement, EventRequirementTable>
{

	public virtual bool HasCustomKey
	{
		 get { } //Length: 3
	}

	public EventRequirementTable() { }

	public virtual bool get_HasCustomKey() { }

}

