namespace Uncapped;

[ClassInterfaceConstraint]
public interface IEvent
{

	public void Trigger(EventContext eventContext) { }

}

