namespace Uncapped.Utils;

public interface IListenerStack
{

	public void Clear() { }

	public void Pop() { }

	public void Push(T listenerSet) { }

}

