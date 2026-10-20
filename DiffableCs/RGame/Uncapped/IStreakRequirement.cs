namespace Uncapped;

[ClassInterfaceConstraint]
public interface IStreakRequirement
{

	public List<IStreakTarget> StreakTargets
	{
		 get { } //Length: 0
	}

	public List<IStreakTarget> get_StreakTargets() { }

}

