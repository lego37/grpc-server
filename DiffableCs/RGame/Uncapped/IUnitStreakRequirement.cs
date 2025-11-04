namespace Uncapped;

public interface IUnitStreakRequirement : IStreakRequirement
{

	public UnitType TargetUnitType
	{
		 get { } //Length: 0
	}

	public UnitType get_TargetUnitType() { }

}

