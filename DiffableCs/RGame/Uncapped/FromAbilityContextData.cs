namespace Uncapped;

public class FromAbilityContextData : IContextData
{
	public IntKey<Ability> Ability; //Field offset: 0x10

	public FromAbilityContextData() { }

	private override void Uncapped.IContextData.Release() { }

}

