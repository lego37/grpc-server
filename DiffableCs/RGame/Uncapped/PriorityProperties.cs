namespace Uncapped;

[DisplayName("PriorityProperties")]
public class PriorityProperties : IEventProperty
{
	public int PlayingPriority; //Field offset: 0x10
	public int InterruptPriority; //Field offset: 0x14
	public bool NeedToBeReplacedAfterComplete; //Field offset: 0x18

	public PriorityProperties() { }

	public virtual string ToString() { }

}

