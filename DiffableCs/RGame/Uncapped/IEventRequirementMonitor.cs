namespace Uncapped;

public interface IEventRequirementMonitor
{

	public IEventRequirement Requirement
	{
		 get { } //Length: 0
	}

	public IEventRequirement get_Requirement() { }

	public bool IsRepresentativeRequirement(EventContext eventcontext) { }

	public bool MeetRequirement(EventContext eventcontext) { }

}

