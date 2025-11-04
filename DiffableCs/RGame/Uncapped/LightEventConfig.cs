namespace Uncapped;

[DisplayName("Light")]
public class LightEventConfig : UnitEventData
{
	[SerializeField]
	public LightEventPayload Data; //Field offset: 0x18

	public LightEventConfig() { }

	public virtual void Trigger(EventContext eventContext) { }

}

