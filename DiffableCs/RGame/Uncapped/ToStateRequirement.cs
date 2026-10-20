namespace Uncapped;

public class ToStateRequirement : IEventRequirement, IEvaluateContext, IStateRequirement
{
	public EntityState State; //Field offset: 0x10

	private override string Uncapped.IEventRequirement.Name
	{
		private get { } //Length: 455
	}

	private override EntityState Uncapped.IStateRequirement.FromState
	{
		private get { } //Length: 6
	}

	private override bool Uncapped.IStateRequirement.HasStateTransition
	{
		private get { } //Length: 3
	}

	private override EntityState Uncapped.IStateRequirement.ToState
	{
		private get { } //Length: 112
	}

	public ToStateRequirement() { }

	private override bool Uncapped.IEvaluateContext.Evaluate(EventContext context) { }

	private override string Uncapped.IEventRequirement.get_Name() { }

	private override EntityState Uncapped.IStateRequirement.get_FromState() { }

	private override bool Uncapped.IStateRequirement.get_HasStateTransition() { }

	private override EntityState Uncapped.IStateRequirement.get_ToState() { }

}

