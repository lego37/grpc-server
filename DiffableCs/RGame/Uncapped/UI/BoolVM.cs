namespace Uncapped.UI;

public class BoolVM : ViewModel
{
	[SerializeField]
	private bool _resetToDefaultOnRelease; //Field offset: 0x50
	[SerializeField]
	private bool _defaultValue; //Field offset: 0x51
	private bool _value; //Field offset: 0x52

	public private bool Value
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public BoolVM() { }

	public virtual void Create() { }

	public bool get_Value() { }

	public virtual void Release() { }

	private void set_Value(bool value) { }

	public void ToggleValue() { }

	public void UpdateValue(bool newValue) { }

}

