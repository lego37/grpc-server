namespace Uncapped.UI;

public class ColorVM : ViewModel
{
	[HideInInspector]
	[SerializeField]
	private IntKey<ColorType> _colorKey; //Field offset: 0x50

	public private IntKey<ColorType> ColorKey
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public ColorVM() { }

	public IntKey<ColorType> get_ColorKey() { }

	private void set_ColorKey(IntKey<ColorType> value) { }

}

