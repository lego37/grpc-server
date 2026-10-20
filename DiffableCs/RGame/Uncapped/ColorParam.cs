namespace Uncapped;

public class ColorParam : BaseColorParam
{
	[SerializeField]
	private Color _color; //Field offset: 0x20

	public virtual Color Color
	{
		 get { } //Length: 11
	}

	public ColorParam() { }

	public virtual Color get_Color() { }

}

