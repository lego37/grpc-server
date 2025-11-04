namespace Uncapped.UI;

public class DigitalCurrencyModel : IObservableModel
{
	private int _count; //Field offset: 0x10
	private Action _modelChanged; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 112
		 set { } //Length: 25
	}

	public DigitalCurrencyModel() { }

	public int get_Count() { }

	public void set_Count(int value) { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

