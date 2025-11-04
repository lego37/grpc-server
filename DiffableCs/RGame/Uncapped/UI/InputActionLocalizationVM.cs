namespace Uncapped.UI;

public class InputActionLocalizationVM : ViewModel<HotkeyBindingItemModel>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InputBinding, String> <>9__12_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetLocalizedInputActionName>b__12_1(InputBinding binding) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public int bindingIndex; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <GetLocalizedInputActionName>b__0(InputBinding binding, int index) { }

	}

	private KeyboardTranslationTable _keyboardTranslationTable; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private string _hotkeyName; //Field offset: 0x68

	public private string HotkeyName
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public InputActionLocalizationVM() { }

	public virtual void Create() { }

	public string get_HotkeyName() { }

	private string GetLocalizedInputActionName(IntKey<InputActionPanelMapping> inputActionKey) { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void OnInputActionRebindCompleted(HotkeyBindingResultModel result) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_HotkeyName(string value) { }

}

