namespace Uncapped;

public class FloatParam : BaseFloatParam
{
	[SerializeField]
	private float _float; //Field offset: 0x20

	public virtual float Float
	{
		 get { } //Length: 6
	}

	public FloatParam() { }

	public virtual float get_Float() { }

}

