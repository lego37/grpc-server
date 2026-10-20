namespace Uncapped;

public class TriggerEventPropertyAdditionalEvents : MonoBehaviour
{
	public IntKey<EventRequirementDataElement>[] EventData; //Field offset: 0x20
	[SerializeReference]
	public IEvent LocalEventData; //Field offset: 0x28

	public TriggerEventPropertyAdditionalEvents() { }

}

