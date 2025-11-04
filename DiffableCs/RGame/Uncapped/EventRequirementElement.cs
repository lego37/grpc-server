namespace Uncapped;

public class EventRequirementElement : IntegerElement<EventRequirementElement, EventRequirementTable>, IEventRequirementMonitor
{
	public string Name; //Field offset: 0x18
	[SerializeReference]
	public IEventRequirement Requirement; //Field offset: 0x20
	[SerializeReference]
	public Condition[] Conditions; //Field offset: 0x28

	private override IEventRequirement Uncapped.IEventRequirementMonitor.Requirement
	{
		private get { } //Length: 5
	}

	public EventRequirementElement() { }

	public void DefaultName() { }

	public virtual string GetName() { }

	private override IEventRequirement Uncapped.IEventRequirementMonitor.get_Requirement() { }

	private override bool Uncapped.IEventRequirementMonitor.IsRepresentativeRequirement(EventContext eventcontext) { }

	private override bool Uncapped.IEventRequirementMonitor.MeetRequirement(EventContext eventContext) { }

}

