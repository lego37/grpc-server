namespace Uncapped;

public class ServerErrorStringEntry : IntegerElement<ServerErrorStringEntry, ServerErrorStringTable>
{
	public Error ErrorType; //Field offset: 0x18
	public LocalizedString Description; //Field offset: 0x20

	public ServerErrorStringEntry() { }

	public virtual string GetName() { }

}

