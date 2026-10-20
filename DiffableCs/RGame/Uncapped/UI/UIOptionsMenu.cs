namespace Uncapped.UI;

public class UIOptionsMenu : ViewModel, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResetOptionItem, Boolean> <>9__66_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <DoesResetRequireClientRestart>b__66_0(IResetOptionItem vm) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		public UIOptionsMenu <>4__this; //Field offset: 0x10
		public ModalConfirmVM modalConfirm; //Field offset: 0x18

		public <>c__DisplayClass63_0() { }

		internal void <TryResetSetting>b__0() { }

		internal void <TryResetSetting>b__1() { }

		internal void <TryResetSetting>b__2() { }

		internal void <TryResetSetting>b__3() { }

	}

	private PlayerInputHandler _playerInputHandler; //Field offset: 0x50
	private IUIObjectPool _pool; //Field offset: 0x58
	private ScreenManager _screenManager; //Field offset: 0x60
	private PlayerInputHandler _inputHandler; //Field offset: 0x68
	private SignalRouter _signalRouter; //Field offset: 0x70
	private InputBindManager _inputBindManager; //Field offset: 0x78
	private IResetOptionItem[] _optionSettingItems; //Field offset: 0x80
	[SerializeField]
	private ModalConfirmModel _requireRestartModel; //Field offset: 0x88
	[SerializeField]
	private UITab _graphicsTab; //Field offset: 0x90
	[SerializeField]
	private LocalizedString _graphicsTabLocalizedName; //Field offset: 0x98
	[SerializeField]
	private GameObject _graphicsTabContainer; //Field offset: 0xA0
	private IResetOptionItem[] _graphicsTabSettingItems; //Field offset: 0xA8
	[SerializeField]
	private UITab _soundTab; //Field offset: 0xB0
	[SerializeField]
	private LocalizedString _soundTabLocalizedName; //Field offset: 0xB8
	[SerializeField]
	private GameObject _soundTabContainer; //Field offset: 0xC0
	private IResetOptionItem[] _soundTabSettingItems; //Field offset: 0xC8
	[SerializeField]
	private UITab _gameplayTab; //Field offset: 0xD0
	[SerializeField]
	private LocalizedString _gameplayTabLocalizedName; //Field offset: 0xD8
	[SerializeField]
	private GameObject _gameplayTabContainer; //Field offset: 0xE0
	private IResetOptionItem[] _gameplayTabSettingItems; //Field offset: 0xE8
	[SerializeField]
	private UITab _hotkeyTab; //Field offset: 0xF0
	[SerializeField]
	private LocalizedString _hotkeyTabLocalizedName; //Field offset: 0xF8
	[SerializeField]
	private UITab _generalTab; //Field offset: 0x100
	[SerializeField]
	private LocalizedString _generalTabLocalizedName; //Field offset: 0x108
	[SerializeField]
	private GameObject _generalTabContainer; //Field offset: 0x110
	private IResetOptionItem[] _generalTabSettingItems; //Field offset: 0x118
	private OptionsTab _activeTab; //Field offset: 0x120
	private bool _isScreenFullPercentage; //Field offset: 0x124
	private bool _isWindowScreenMode; //Field offset: 0x125
	private int _screenWidth; //Field offset: 0x128
	private int _screenHeight; //Field offset: 0x12C
	private bool _isVSyncControlledExternally; //Field offset: 0x130

	public private OptionsTab ActiveTab
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool IsScreenFullPercentage
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsVSyncControlledExternally
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsWindowScreenMode
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private int ScreenHeight
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private int ScreenWidth
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	private IGraphicSettingsObserver VariableRegisterGraphics
	{
		private get { } //Length: 7
	}

	public UIOptionsMenu() { }

	public virtual void Create() { }

	private bool DoesResetRequireClientRestart(IResetOptionItem[] optionSettingItems) { }

	public OptionsTab get_ActiveTab() { }

	public bool get_IsScreenFullPercentage() { }

	public bool get_IsVSyncControlledExternally() { }

	public bool get_IsWindowScreenMode() { }

	public int get_ScreenHeight() { }

	public int get_ScreenWidth() { }

	private IGraphicSettingsObserver get_VariableRegisterGraphics() { }

	private void HandleVSyncExternalControlChange(Variable vsyncExternalControl) { }

	public virtual void Initialize() { }

	private void InitializeBindables() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void OnFullScreenModeChanged(object sender, FullScreenMode mode) { }

	public void OnPlayFTUEButtonClicked() { }

	private void OnScreenPercentageChanged(int percentage) { }

	private void OnScreenSizeChanged(object sender, Vector2Int size) { }

	public void OnWatchCinematicButtonClicked() { }

	public virtual void Release() { }

	private void ResetGraphicsSettings(IResetOptionItem[] optionSettingItems, ModalConfirmVM dialogVM) { }

	private void ResetHotkeyBinding() { }

	private void ResetOptionSettings(IResetOptionItem[] optionSettingItems, ModalConfirmVM dialogVM) { }

	private void set_ActiveTab(OptionsTab value) { }

	private void set_IsScreenFullPercentage(bool value) { }

	private void set_IsVSyncControlledExternally(bool value) { }

	private void set_IsWindowScreenMode(bool value) { }

	private void set_ScreenHeight(int value) { }

	private void set_ScreenWidth(int value) { }

	public void TryResetSetting() { }

	public void UpdateActiveOptionTab() { }

}

