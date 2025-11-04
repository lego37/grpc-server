namespace Uncapped;

public class EventRequirementConditional : IEventRequirement, IEvaluateContext, IEvaluateContextConditional
{
	public IntKey<EventRequirementElement> EventRequirementFromTable; //Field offset: 0x10
	public EventRequirementElement CustomRequirement; //Field offset: 0x18
	public LogicOperator LogicOperator; //Field offset: 0x20

	private override LogicOperator Uncapped.IEvaluateContextConditional.LogicOperator
	{
		private get { } //Length: 4
	}

	private override string Uncapped.IEventRequirement.Name
	{
		private get { } //Length: 30
	}

	public EventRequirementConditional() { }

	public EventRequirementElement ResolveEventRequirement() { }

	private override bool Uncapped.IEvaluateContext.Evaluate(EventContext context) { }

	private override LogicOperator Uncapped.IEvaluateContextConditional.get_LogicOperator() { }

	private override string Uncapped.IEventRequirement.get_Name() { }

}

