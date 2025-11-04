namespace Uncapped;

public class MenuUIAudioManager : BaseListener, IReleaseHandler, IInjectGameDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UI, IEnumerable`1<MenuUIState>> <>9__13_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<MenuUIState> <ResetUIState>b__13_1(UI screen) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public UI screen; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal MenuUIState <ResetUIState>b__2(MenuUIStateLabel label) { }

	}

	private AnnouncerManager _announcerManager; //Field offset: 0x38
	private List<SignalStream> _uiScreenSignalStream; //Field offset: 0x40
	[CompilerGenerated]
	private MenuUIState[] <MenuUIStates>k__BackingField; //Field offset: 0x48

	public Variable MenuUISavedStates
	{
		 get { } //Length: 30
	}

	public private MenuUIState[] MenuUIStates
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public MenuUIAudioManager() { }

	[CompilerGenerated]
	private void <ConnectReceiver>b__14_0() { }

	[CompilerGenerated]
	private void <ResetUIState>b__13_0() { }

	[CompilerGenerated]
	private void <UpdateMenuUIStates>b__17_0() { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	public Variable get_MenuUISavedStates() { }

	[CompilerGenerated]
	public MenuUIState[] get_MenuUIStates() { }

	public void Init() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	private void LoadUIState() { }

	protected virtual void ProcessSignal(Signal signal) { }

	public override void Release() { }

	public void ResetUIState() { }

	private void SaveUIState() { }

	[CompilerGenerated]
	private void set_MenuUIStates(MenuUIState[] value) { }

	private void UpdateMenuUIStates() { }

}

