namespace Uncapped;

public abstract class CrispOutput
{
	public float CustomWeight; //Field offset: 0x0
	public CrispWeight Weight; //Field offset: 0x0
	public T ApplyTo; //Field offset: 0x0
	public Arithmetic Arithmetic; //Field offset: 0x0

	public abstract uint ApplyToAsIndex
	{
		 get { } //Length: 0
	}

	protected CrispOutput`1() { }

	public abstract uint get_ApplyToAsIndex() { }

	private bool ShowCustomField() { }

}

