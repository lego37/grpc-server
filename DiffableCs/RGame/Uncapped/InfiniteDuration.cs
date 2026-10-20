namespace Uncapped;

[DisplayName("Infinite")]
public class InfiniteDuration : IDuration
{

	public InfiniteDuration() { }

	public virtual string ToString() { }

	private override Nullable<Single> Uncapped.IDuration.GetDuration(EventContext eventContext) { }

}

