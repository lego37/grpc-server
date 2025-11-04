namespace Uncapped.UI;

public class ProgressBarVM : ViewModel<ProgressBarModel>
{
	[SerializeField]
	private Progressor _progressBar; //Field offset: 0x58
	private float _fromValue; //Field offset: 0x60
	private float _toValue; //Field offset: 0x64
	private UnityAction<Single> _onProgressUpdate; //Field offset: 0x68
	private UnityAction _onProgressEndReached; //Field offset: 0x70

	public private float FromValue
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public private float ToValue
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public ProgressBarVM() { }

	private void AddListeners() { }

	public float get_FromValue() { }

	public float get_ToValue() { }

	private void InvokeProrgessionAnimationFinishedEvent() { }

	protected virtual void RefreshViewModel() { }

	private void RemovePreviousListeners() { }

	private void set_FromValue(float value) { }

	private void set_ToValue(float value) { }

}

