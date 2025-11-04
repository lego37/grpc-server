namespace Doozy.Runtime.Reactor;

public abstract class MetaProgressTarget : ProgressTarget
{
	[SerializeField]
	protected T Target; //Field offset: 0x0

	public T target
	{
		 get { } //Length: 5
	}

	protected MetaProgressTarget`1() { }

	public T get_target() { }

}

