namespace Uncapped;

public class HitEventRequirement : IEventRequirement, IEvaluateContext
{
	public IntKey<EventRequirementElement> AttackRequirement; //Field offset: 0x10

	private override string Uncapped.IEventRequirement.Name
	{
		private get { } //Length: 49
	}

	public HitEventRequirement() { }

	private override bool Uncapped.IEvaluateContext.Evaluate(EventContext context) { }

	private override string Uncapped.IEventRequirement.get_Name() { }

}

