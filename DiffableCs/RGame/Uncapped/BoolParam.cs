namespace Uncapped;

public class BoolParam : BaseFloatParam
{
	[SerializeField]
	private bool _bool; //Field offset: 0x20

	public virtual float Float
	{
		 get { } //Length: 19
	}

	public BoolParam() { }

	public virtual float get_Float() { }

}

