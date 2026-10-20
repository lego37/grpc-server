namespace Uncapped;

public class FromToStateRequirement : IEventRequirement, IEvaluateContext, IStateRequirement
{
	public EntityState From; //Field offset: 0x10
	public EntityState To; //Field offset: 0x14

	private override string Uncapped.IEventRequirement.Name
	{
		private get { } //Length: 782
	}

	private override EntityState Uncapped.IStateRequirement.FromState
	{
		private get { } //Length: 112
	}

	private override bool Uncapped.IStateRequirement.HasStateTransition
	{
		private get { } //Length: 3
	}

	private override EntityState Uncapped.IStateRequirement.ToState
	{
		private get { } //Length: 4
	}

	public FromToStateRequirement() { }

	private override bool Uncapped.IEvaluateContext.Evaluate(EventContext context) { }

	private override string Uncapped.IEventRequirement.get_Name() { }

	private override EntityState Uncapped.IStateRequirement.get_FromState() { }

	private override bool Uncapped.IStateRequirement.get_HasStateTransition() { }

	private override EntityState Uncapped.IStateRequirement.get_ToState() { }

}

