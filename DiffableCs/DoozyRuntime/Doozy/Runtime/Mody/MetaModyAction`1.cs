namespace Doozy.Runtime.Mody;

public abstract class MetaModyAction : ModyAction
{
	public T ActionValue; //Field offset: 0x0
	[CompilerGenerated]
	private UnityAction<T> <actionCallback>k__BackingField; //Field offset: 0x0

	public private UnityAction<T> actionCallback
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected MetaModyAction`1(MonoBehaviour behaviour, string actionName, UnityAction<T> callback) { }

	[CompilerGenerated]
	public UnityAction<T> get_actionCallback() { }

	protected virtual void Run(Signal signal) { }

	[CompilerGenerated]
	private void set_actionCallback(UnityAction<T> value) { }

	public void SetValue(T value) { }

	public virtual bool SetValue(object objectValue) { }

	internal virtual bool SetValue(object objectValue, bool restrictValueType) { }

}

