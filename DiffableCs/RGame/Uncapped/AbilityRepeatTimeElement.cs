namespace Uncapped;

public class AbilityRepeatTimeElement : IntegerElement<AbilityRepeatTimeElement, AbilityRepeatTimeTable>
{
	public AbilityCastType CastType; //Field offset: 0x18
	[Range(0, 1)]
	[Tooltip("Duration in seconds before repeated ability invocations are allowed to 'kick in'")]
	public float InitialDelay; //Field offset: 0x1C
	[Range(0, 1)]
	[Tooltip("Duration in seconds between repeated ability invocations (e.g. Every x seconds, the ability is repeated when the button is held down)")]
	public float RepeatCadence; //Field offset: 0x20

	public AbilityRepeatTimeElement() { }

	public virtual string GetName() { }

}

