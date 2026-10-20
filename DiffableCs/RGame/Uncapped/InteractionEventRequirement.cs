namespace Uncapped;

public class InteractionEventRequirement : IEventRequirement, IEvaluateContext
{
	public InteractionType Interaction; //Field offset: 0x10

	private override string Uncapped.IEventRequirement.Name
	{
		private get { } //Length: 163
	}

	public InteractionEventRequirement() { }

	private override bool Uncapped.IEvaluateContext.Evaluate(EventContext context) { }

	private override string Uncapped.IEventRequirement.get_Name() { }

}

