namespace Uncapped;

[DisplayName("Context Aware")]
public class ContextKnownDuration : IDuration
{

	public ContextKnownDuration() { }

	public virtual string ToString() { }

	private override Nullable<Single> Uncapped.IDuration.GetDuration(EventContext eventContext) { }

}

