namespace Uncapped;

public class InteractionContextData : IContextData
{
	public InteractionType InteractionInput; //Field offset: 0x10

	public InteractionContextData() { }

	private override void Uncapped.IContextData.Release() { }

}

