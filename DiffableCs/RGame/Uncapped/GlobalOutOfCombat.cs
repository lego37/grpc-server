namespace Uncapped;

public class GlobalOutOfCombat
{
	[SerializeField]
	private IntKey<Modifier>[] _modifiers; //Field offset: 0x10

	public IntKey<Modifier>[] Modifiers
	{
		 get { } //Length: 5
	}

	public GlobalOutOfCombat() { }

	public IntKey<Modifier>[] get_Modifiers() { }

	public GlobalOutOfCombat ToProto() { }

}

