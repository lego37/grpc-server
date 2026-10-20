namespace Uncapped;

public class BoomStreakStateRequirement : IEventRequirement, IEvaluateContext, IUnitStreakRequirement, IStreakRequirement, IStateRequirement, ILabelRequirement
{
	public EntityStatePrereq Prereq; //Field offset: 0x10
	public IntKey<UnitType> TargetUnitType; //Field offset: 0x18
	[SerializeReference]
	public List<IStreakTarget> BoomStreakTargets; //Field offset: 0x20

	private override string Uncapped.IEventRequirement.Name
	{
		private get { } //Length: 7
	}

	private override LabelFilter Uncapped.ILabelRequirement.LabelFilter
	{
		private get { } //Length: 27
	}

	private override PresentationLabelFilter Uncapped.ILabelRequirement.PresentationLabelFilter
	{
		private get { } //Length: 3
	}

	private override EntityState Uncapped.IStateRequirement.FromState
	{
		private get { } //Length: 26
	}

	private override bool Uncapped.IStateRequirement.HasStateTransition
	{
		private get { } //Length: 30
	}

	private override EntityState Uncapped.IStateRequirement.ToState
	{
		private get { } //Length: 26
	}

	private override List<IStreakTarget> Uncapped.IStreakRequirement.StreakTargets
	{
		private get { } //Length: 5
	}

	private override UnitType Uncapped.IUnitStreakRequirement.TargetUnitType
	{
		private get { } //Length: 102
	}

	public BoomStreakStateRequirement() { }

	private bool CheckStreakRequirements(IStreakRequirement streakReq, StreakData eventData) { }

	private override bool Uncapped.IEvaluateContext.Evaluate(EventContext context) { }

	private override string Uncapped.IEventRequirement.get_Name() { }

	private override LabelFilter Uncapped.ILabelRequirement.get_LabelFilter() { }

	private override PresentationLabelFilter Uncapped.ILabelRequirement.get_PresentationLabelFilter() { }

	private override EntityState Uncapped.IStateRequirement.get_FromState() { }

	private override bool Uncapped.IStateRequirement.get_HasStateTransition() { }

	private override EntityState Uncapped.IStateRequirement.get_ToState() { }

	private override List<IStreakTarget> Uncapped.IStreakRequirement.get_StreakTargets() { }

	private override UnitType Uncapped.IUnitStreakRequirement.get_TargetUnitType() { }

	private string UniqueName() { }

}

