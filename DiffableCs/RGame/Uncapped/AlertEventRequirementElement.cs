namespace Uncapped;

public class AlertEventRequirementElement : IntegerElement<AlertEventRequirementElement, AlertEventRequirementTable>
{
	[Tooltip("The name of the game event to trigger announcer event")]
	public string EventName; //Field offset: 0x18

	public AlertEventRequirementElement() { }

	public virtual string GetName() { }

}

