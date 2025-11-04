namespace Doozy.Runtime.Mody.Actions;

public class SimpleModyAction : ModyAction
{
	[CompilerGenerated]
	private UnityAction <actionCallback>k__BackingField; //Field offset: 0x98

	public private UnityAction actionCallback
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SimpleModyAction(MonoBehaviour behaviour, string actionName, UnityAction callback) { }

	[CompilerGenerated]
	public UnityAction get_actionCallback() { }

	protected virtual void Run(Signal signal) { }

	[CompilerGenerated]
	private void set_actionCallback(UnityAction value) { }

	public virtual bool SetValue(object objectValue) { }

	internal virtual bool SetValue(object objectValue, bool restrictValueType) { }

}

