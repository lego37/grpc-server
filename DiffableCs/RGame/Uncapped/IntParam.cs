namespace Uncapped;

public class IntParam : BaseFloatParam
{
	[SerializeField]
	private int _int; //Field offset: 0x20

	public virtual float Float
	{
		 get { } //Length: 9
	}

	public IntParam() { }

	public virtual float get_Float() { }

}

