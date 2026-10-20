namespace Uncapped;

public class RequirementList : IEventRequirement, IEvaluateContext
{
	public EventRequirementConditional[] Requirements; //Field offset: 0x10

	private override string Uncapped.IEventRequirement.Name
	{
		private get { } //Length: 49
	}

	public RequirementList() { }

	private override bool Uncapped.IEvaluateContext.Evaluate(EventContext context) { }

	private override string Uncapped.IEventRequirement.get_Name() { }

}

