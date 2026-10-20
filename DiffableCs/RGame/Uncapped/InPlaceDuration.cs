namespace Uncapped;

[DisplayName("User Specified")]
public class InPlaceDuration : IDuration
{
	public float Duration; //Field offset: 0x10

	public InPlaceDuration() { }

	public virtual string ToString() { }

	private override Nullable<Single> Uncapped.IDuration.GetDuration(EventContext eventContext) { }

}

