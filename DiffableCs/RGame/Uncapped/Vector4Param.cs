namespace Uncapped;

public class Vector4Param : BaseColorParam
{
	[SerializeField]
	private Vector2 _firstVector; //Field offset: 0x20
	[SerializeField]
	private Vector2 _secondVector; //Field offset: 0x28

	public virtual Color Color
	{
		 get { } //Length: 27
	}

	public Vector4Param() { }

	public virtual Color get_Color() { }

}

