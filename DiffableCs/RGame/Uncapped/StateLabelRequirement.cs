namespace Uncapped;

public class StateLabelRequirement : IEventRequirement, IEvaluateContext, IStateRequirement, ILabelRequirement
{
	public EntityStatePrereq Prereq; //Field offset: 0x10
	public PresentationLabelFilter PresentationLabelFilter; //Field offset: 0x18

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
		private get { } //Length: 5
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

	public StateLabelRequirement() { }

	private override bool Uncapped.IEvaluateContext.Evaluate(EventContext context) { }

	private override string Uncapped.IEventRequirement.get_Name() { }

	private override LabelFilter Uncapped.ILabelRequirement.get_LabelFilter() { }

	private override PresentationLabelFilter Uncapped.ILabelRequirement.get_PresentationLabelFilter() { }

	private override EntityState Uncapped.IStateRequirement.get_FromState() { }

	private override bool Uncapped.IStateRequirement.get_HasStateTransition() { }

	private override EntityState Uncapped.IStateRequirement.get_ToState() { }

	private string UniqueName() { }

}

