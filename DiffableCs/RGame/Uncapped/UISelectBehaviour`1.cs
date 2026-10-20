namespace Uncapped;

public abstract class UISelectBehaviour : MonoEventProvider
{
	protected ISelectionDataProvider<T> _selectionData; //Field offset: 0x0

	protected abstract T Data
	{
		 get { } //Length: 0
	}

	protected UISelectBehaviour`1() { }

	protected abstract T get_Data() { }

	protected abstract void OnDeselected() { }

	public void OnSelect() { }

	protected abstract void OnSelected() { }

	public void Refresh() { }

	public void SetDataProvider(ISelectionDataProvider<T> provider) { }

}

