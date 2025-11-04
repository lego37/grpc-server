namespace Uncapped;

public class EntityStatePrereq
{
	public bool AnyState; //Field offset: 0x10
	public EntityState From; //Field offset: 0x14
	public EntityState State; //Field offset: 0x18
	public LabelFilter LabelFilter; //Field offset: 0x20

	public EntityStatePrereq() { }

}

