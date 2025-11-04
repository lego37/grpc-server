namespace Uncapped;

public interface ISelectionDataProvider
{

	public T Data
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public T get_Data() { }

	public void Refresh() { }

	public void set_Data(T value) { }

}

