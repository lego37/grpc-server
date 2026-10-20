namespace Uncapped;

public class HDRColorParam : BaseColorParam
{
	[ColorUsage(True, True)]
	[SerializeField]
	private Color _hdrColor; //Field offset: 0x20

	public virtual Color Color
	{
		 get { } //Length: 11
	}

	public HDRColorParam() { }

	public virtual Color get_Color() { }

}

