namespace Uncapped.UI;

public class OptionSettingVM : ViewModel<T>, IInjectMenuDependencies, IResetOptionItem, IRevertOptionItem
{
	[SerializeField]
	protected IntKey<OptionSettingElement> _optionSettingElement; //Field offset: 0x0
	private IUIObjectPool _pool; //Field offset: 0x0
	protected SignalRouter _signalRouter; //Field offset: 0x0
	private IntKey<OptionSettingElement> _optionSettingIntKey; //Field offset: 0x0

	public IntKey<OptionSettingElement> OptionSettingIntKey
	{
		 get { } //Length: 4
		 set { } //Length: 154
	}

	public OptionSettingVM`1() { }

	[CompilerGenerated]
	private void <ShowSettingChangedPrompt>b__9_0() { }

	public IntKey<OptionSettingElement> get_OptionSettingIntKey() { }

	public virtual void Initialize() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public override bool RequiresClientRestart() { }

	public override void ResetSetting() { }

	public override void RevertSetting() { }

	protected void set_OptionSettingIntKey(IntKey<OptionSettingElement> value) { }

	public void ShowSettingChangedPrompt() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

