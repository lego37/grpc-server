namespace Doozy.Runtime.Reactor.Targets;

public abstract class ReactorMetaColorTarget : ReactorColorTarget
{
	public T Target; //Field offset: 0x0

	public virtual bool hasTarget
	{
		 get { } //Length: 9
	}

	protected ReactorMetaColorTarget`1() { }

	public virtual bool get_hasTarget() { }

}

