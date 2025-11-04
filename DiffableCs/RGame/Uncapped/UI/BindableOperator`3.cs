namespace Uncapped.UI;

public abstract class BindableOperator : ViewModel
{
	private FirstInputType _firstValue; //Field offset: 0x0
	private SecondInputType _secondValue; //Field offset: 0x0
	private OutputType _outputValue; //Field offset: 0x0

	[Tooltip("Shown in inspector editor preview debugging only. This value will not be saved.")]
	public FirstInputType FirstValue
	{
		 get { } //Length: 5
		 set { } //Length: 241
	}

	public private OutputType OutputValue
	{
		 get { } //Length: 5
		private set { } //Length: 160
	}

	[Tooltip("Shown in inspector editor preview debugging only. This value will not be saved.")]
	public SecondInputType SecondValue
	{
		 get { } //Length: 5
		 set { } //Length: 241
	}

	private bool ShouldUpdateOutputValue
	{
		private get { } //Length: 5
	}

	protected BindableOperator`3() { }

	public FirstInputType get_FirstValue() { }

	public OutputType get_OutputValue() { }

	public SecondInputType get_SecondValue() { }

	private bool get_ShouldUpdateOutputValue() { }

	public virtual void Initialize() { }

	protected abstract OutputType PerformOperation(FirstInputType firstValue, SecondInputType secondValue) { }

	public void set_FirstValue(FirstInputType value) { }

	private void set_OutputValue(OutputType value) { }

	public void set_SecondValue(SecondInputType value) { }

}

