namespace Doozy.Runtime.UIManager.Modules;

[AddComponentMenu("Mody/UnityEvent Module")]
public class UnityEventModule : ModyModule
{
	public const string k_DefaultModuleName = "UnityEvent"; //Field offset: 0x0
	public UnityEvent Event; //Field offset: 0x38
	public SimpleModyAction InvokeEvent; //Field offset: 0x40

	public UnityEventModule() { }

	public UnityEventModule(string moduleName) { }

	public void ExecuteInvokeEvent() { }

	protected virtual void SetupActions() { }

}

