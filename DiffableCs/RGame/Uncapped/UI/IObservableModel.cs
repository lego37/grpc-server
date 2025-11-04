namespace Uncapped.UI;

public interface IObservableModel
{

	public void Observe(IModelObserver observer) { }

	public void Unobserve(IModelObserver observer) { }

}

