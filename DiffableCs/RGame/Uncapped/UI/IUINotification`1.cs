namespace Uncapped.UI;

public interface IUINotification : IUINotification
{

	public T ObjectInstance
	{
		 get { } //Length: 0
	}

	public IUIObjectPool UIPool
	{
		 get { } //Length: 0
	}

	public T get_ObjectInstance() { }

	public IUIObjectPool get_UIPool() { }

}

