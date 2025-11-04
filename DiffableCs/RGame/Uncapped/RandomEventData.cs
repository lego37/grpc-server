namespace Uncapped;

public class RandomEventData : RandomConfig<EventWithWeight>
{
	public EventWithWeight[] Events; //Field offset: 0x18

	public virtual EventWithWeight[] ElementList
	{
		 get { } //Length: 5
	}

	public RandomEventData() { }

	public virtual EventWithWeight[] get_ElementList() { }

}

