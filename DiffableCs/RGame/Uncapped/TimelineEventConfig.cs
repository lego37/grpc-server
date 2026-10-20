namespace Uncapped;

[DisplayName("Play Timeline")]
public class TimelineEventConfig : UnitEventData
{
	public TimelineAsset Timeline; //Field offset: 0x18

	public TimelineEventConfig() { }

	public virtual void Trigger(EventContext eventContext) { }

}

