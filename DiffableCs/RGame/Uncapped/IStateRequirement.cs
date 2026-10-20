namespace Uncapped;

public interface IStateRequirement
{

	public EntityState FromState
	{
		 get { } //Length: 0
	}

	public bool HasStateTransition
	{
		 get { } //Length: 0
	}

	public EntityState ToState
	{
		 get { } //Length: 0
	}

	public EntityState get_FromState() { }

	public bool get_HasStateTransition() { }

	public EntityState get_ToState() { }

}

