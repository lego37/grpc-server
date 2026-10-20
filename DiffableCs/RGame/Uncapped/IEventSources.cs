namespace Uncapped;

public interface IEventSources
{

	public IntKey<EventCollection>[] EventCollections
	{
		 get { } //Length: 0
	}

	public UnitStateEvent[] Events
	{
		 get { } //Length: 0
	}

	public IntKey<EventCollection>[] get_EventCollections() { }

	public UnitStateEvent[] get_Events() { }

}

