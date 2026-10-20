namespace Doozy.Runtime.Reactor.Targets;

public abstract class ReactorMetaSpriteTarget : ReactorSpriteTarget
{
	public T Target; //Field offset: 0x0

	public virtual bool hasTarget
	{
		 get { } //Length: 9
	}

	protected ReactorMetaSpriteTarget`1() { }

	public virtual bool get_hasTarget() { }

}

