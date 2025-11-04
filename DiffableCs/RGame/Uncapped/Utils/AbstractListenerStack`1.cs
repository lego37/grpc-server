namespace Uncapped.Utils;

public abstract class AbstractListenerStack : IListenerStack<T>
{
	protected Stack<T> _listenerStack; //Field offset: 0x0

	protected AbstractListenerStack`1() { }

	protected abstract bool CheckEqual(T top, T other) { }

	public override void Clear() { }

	public override void Pop() { }

	public override void Push(T listenerSet) { }

	protected abstract void RegisterListeners() { }

	protected abstract void UnregisterListeners() { }

}

