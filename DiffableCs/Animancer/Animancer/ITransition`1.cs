namespace Animancer;

public interface ITransition : ITransition, IHasKey, IPolymorphic
{

	public TState State
	{
		 get { } //Length: 0
	}

	public TState CreateState() { }

	public TState get_State() { }

}

