namespace Uncapped.UI;

public class SpinnerDialogVM : ViewModel<SpinnerDialogModel>
{
	private WaitType _text; //Field offset: 0x58

	public private WaitType Text
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public SpinnerDialogVM() { }

	public WaitType get_Text() { }

	protected virtual void RefreshViewModel() { }

	private void set_Text(WaitType value) { }

}

