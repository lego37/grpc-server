namespace Animancer;

public interface IHasEvents
{

	public Sequence Events
	{
		 get { } //Length: 0
	}

	public Serializable SerializedEvents
	{
		 get { } //Length: 0
	}

	public Sequence get_Events() { }

	public Serializable get_SerializedEvents() { }

}

