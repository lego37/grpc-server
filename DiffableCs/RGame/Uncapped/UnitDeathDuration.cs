namespace Uncapped;

[DisplayName("Unit Death Duration")]
public class UnitDeathDuration : IDuration
{
	private const float FixedUnitDeathDuration = 3; //Field offset: 0x0

	public UnitDeathDuration() { }

	public virtual string ToString() { }

	private override Nullable<Single> Uncapped.IDuration.GetDuration(EventContext eventContext) { }

}

