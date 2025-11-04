namespace Uncapped;

[RequireComponent(typeof(MenuSceneManager))]
[RequireComponent(typeof(NativePluginLoader))]
[RequireComponent(typeof(Terminal))]
[RequireComponent(typeof(AmbienceManager))]
[RequireComponent(typeof(MusicManager))]
[RequireComponent(typeof(MapManager))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(FogOfWarManager))]
[RequireComponent(typeof(UnitSelector))]
[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(AudioManager))]
public class RGameSingleton : SimpleMonoBehaviourSingleton<RGameSingleton>, IGameDependenciesProvider, IMenuDependenciesProvider, IGameSettingController, IUIRoot, IMainStateProvider
{
	[CompilerGenerated]
	private sealed class <ProcessLateUpdate>d__316 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public RGameSingleton <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <ProcessLateUpdate>d__316(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__315 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public RGameSingleton <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <ProcessUpdate>d__315(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <RunSmokeTestReplayUpdate>d__332 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public String[] replayFiles; //Field offset: 0x18
		public RGameSingleton <>4__this; //Field offset: 0x20
		private String[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30
		private string <rfile>5__4; //Field offset: 0x38
		private FileStream <fileStream>5__5; //Field offset: 0x40
		private int <endFrame>5__6; //Field offset: 0x48
		private StreamWriter <writer>5__7; //Field offset: 0x50

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <RunSmokeTestReplayUpdate>d__332(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class RGameAiSmokeTestState : FSMState<RGameSingleton>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public RGameAiSmokeTestState <>4__this; //Field offset: 0x10
			public string address; //Field offset: 0x18
			public int port; //Field offset: 0x20
			public Action <>9__5; //Field offset: 0x28
			public Action <>9__7; //Field offset: 0x30
			public Action <>9__10; //Field offset: 0x38
			public Action <>9__16; //Field offset: 0x40
			public Func<Boolean> <>9__11; //Field offset: 0x48
			public Action <>9__12; //Field offset: 0x50
			public Func<Boolean> <>9__13; //Field offset: 0x58
			public Action <>9__14; //Field offset: 0x60

			public <>c__DisplayClass6_0() { }

			internal void <RunAISmokeTestUpdate>b__0() { }

			internal void <RunAISmokeTestUpdate>b__1() { }

			internal void <RunAISmokeTestUpdate>b__10() { }

			internal bool <RunAISmokeTestUpdate>b__11() { }

			internal void <RunAISmokeTestUpdate>b__12() { }

			internal bool <RunAISmokeTestUpdate>b__13() { }

			internal void <RunAISmokeTestUpdate>b__14() { }

			internal void <RunAISmokeTestUpdate>b__16() { }

			internal bool <RunAISmokeTestUpdate>b__2() { }

			internal void <RunAISmokeTestUpdate>b__3() { }

			internal void <RunAISmokeTestUpdate>b__5() { }

			internal void <RunAISmokeTestUpdate>b__7() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_1
		{
			public AIPlayerProcess hostAI; //Field offset: 0x10
			public MapMeta currentMapMeta; //Field offset: 0x18

			public <>c__DisplayClass6_1() { }

			internal bool <RunAISmokeTestUpdate>b__4() { }

			internal bool <RunAISmokeTestUpdate>b__6() { }

			internal void <RunAISmokeTestUpdate>b__8(AsyncOperationHandle<Object> handle) { }

			internal bool <RunAISmokeTestUpdate>b__9() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_2
		{
			public AIPlayerProcess joiningAI; //Field offset: 0x10

			public <>c__DisplayClass6_2() { }

			internal bool <RunAISmokeTestUpdate>b__15() { }

		}

		[CompilerGenerated]
		private sealed class <RunAISmokeTestUpdate>d__6 : IEnumerator<Single>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private float <>2__current; //Field offset: 0x14
			public RGameAiSmokeTestState <>4__this; //Field offset: 0x18
			private <>c__DisplayClass6_0 <>8__1; //Field offset: 0x20
			private <>c__DisplayClass6_1 <>8__2; //Field offset: 0x28
			private GameModeConfig[] <gameModes>5__2; //Field offset: 0x30
			private int <gameModeCount>5__3; //Field offset: 0x38
			private int <smokeTestModeIndex>5__4; //Field offset: 0x3C
			private GameModeConfig <gameModeConfig>5__5; //Field offset: 0x40
			private bool <centerCamera>5__6; //Field offset: 0x48
			private int <playerIndex>5__7; //Field offset: 0x4C

			private override float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 6
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 76
			}

			[DebuggerHidden]
			public <RunAISmokeTestUpdate>d__6(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private CoroutineHandle _smokeTestHandle; //Field offset: 0x20
		private readonly float _aISmokeTestStepTimeout; //Field offset: 0x24

		public RGameAiSmokeTestState() { }

		private void AISmokeTestTimeout() { }

		private GameModeConfig[] GetGameModes() { }

		public Nullable<RGameEnvironment> GetTargetEnvironmentAISmokeTest() { }

		[IteratorStateMachine(typeof(<RunAISmokeTestUpdate>d__6))]
		private IEnumerator<Single> RunAISmokeTestUpdate() { }

		public virtual void TransitionIn() { }

		public virtual FSMStatus Update() { }

	}

	private class RGameInGameState : FSMState<RGameSingleton>
	{

		public RGameInGameState() { }

		private void Simulation_SimulationShutdownUIFlow(object _, SimulationShutdownEventArgs e) { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

	}

	private class RGameInitialState : FSMState<RGameSingleton>
	{
		private bool _loggedInSuccessfully; //Field offset: 0x20

		public RGameInitialState() { }

		private void LoginResponseSuccess(LoginResponse _) { }

		private void ResetReturningPlayerUserSettings() { }

		public virtual void TransitionIn() { }

		public virtual FSMStatus Update() { }

	}

	private class RGameJoiningGameState : FSMState<RGameSingleton>
	{
		[CompilerGenerated]
		private GameMode <GameMode>k__BackingField; //Field offset: 0x20

		public internal GameMode GameMode
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			internal set { } //Length: 4
		}

		public RGameJoiningGameState() { }

		[CompilerGenerated]
		public GameMode get_GameMode() { }

		[CompilerGenerated]
		internal void set_GameMode(GameMode value) { }

		public virtual void TransitionIn() { }

		public virtual FSMStatus Update() { }

	}

	private class RGameLegacyTutorial02State : FSMState<RGameSingleton>
	{
		[CompilerGenerated]
		private sealed class <StartBotMatch>d__11 : IEnumerator<Single>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private float <>2__current; //Field offset: 0x14
			public RGameLegacyTutorial02State <>4__this; //Field offset: 0x18

			private override float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 6
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 76
			}

			[DebuggerHidden]
			public <StartBotMatch>d__11(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private bool _noticePopupDismissed; //Field offset: 0x20
		private bool _firstTry; //Field offset: 0x21
		private bool _postGameUIComplete; //Field offset: 0x22
		private bool _tutorialSuccessfullyCompleted; //Field offset: 0x23
		private AudioOwner _audioOwner; //Field offset: 0x28
		private CoroutineHandle _startBotMatchCoroutine; //Field offset: 0x30
		private TutorialBotMatchScreenVM _botMatchDialog; //Field offset: 0x38
		private FrontServerIntegration _frontServer; //Field offset: 0x40

		public RGameLegacyTutorial02State() { }

		[CompilerGenerated]
		private bool <StartBotMatch>b__11_0() { }

		[CompilerGenerated]
		private bool <StartBotMatch>b__11_1() { }

		private void HandleDialogContinue(UITutorialBotMatchDialogDismissSignal _) { }

		private void ShowBotMatchDialog() { }

		private void Simulation_SimulationShutdownUIFlow(object _, SimulationShutdownEventArgs e) { }

		[IteratorStateMachine(typeof(<StartBotMatch>d__11))]
		private IEnumerator<Single> StartBotMatch() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		private void UIPostGameFlow_OnEnd(UIPostGameFlowEndSignal _) { }

		public virtual FSMStatus Update() { }

	}

	private class RGameLoadingGameState : FSMState<RGameSingleton>
	{

		public RGameLoadingGameState() { }

		private void Simulation_GamePresentationStartedUIFlow() { }

		private void Simulation_SimulationShutdownUIFlow(object _, SimulationShutdownEventArgs e) { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

	}

	private class RGameLoadingGameUIState : FSMState<RGameSingleton>
	{
		private bool _isGameUILoaded; //Field offset: 0x20

		public RGameLoadingGameUIState() { }

		private void OnLoadedGameUI(LoadedGameUISignal _) { }

		private void Simulation_SimulationShutdownUIFlow(object _, SimulationShutdownEventArgs e) { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class RGameMainMenuState : FSMState<RGameSingleton>
	{
		public bool ReturnToCustomGameLobby; //Field offset: 0x20
		private bool _startFtue; //Field offset: 0x21
		private Nullable<GameMode> _joiningGameMode; //Field offset: 0x24
		private Nullable<GameMode> _predictJoiningGameMode; //Field offset: 0x2C

		public RGameMainMenuState() { }

		private void OnJoiningGame(JoiningGameSignal signal) { }

		private void OnPredictJoiningGame(PredictJoiningGameSignal signal) { }

		private void OnStartFTUE(StartFTUESignal signal) { }

		private void Simulation_GamePresentationStartedUIFlow() { }

		public virtual void TransitionIn() { }

		public virtual void TransitioningFrom(FSMState<RGameSingleton> previousState) { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class RGamePostGameState : FSMState<RGameSingleton>
	{
		private Nullable<GameMode> _joiningGameMode; //Field offset: 0x20

		public RGamePostGameState() { }

		private void OnJoiningGame(JoiningGameSignal signal) { }

		private void Simulation_GamePresentationStartedUIFlow() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		private void UIPostGameFlow_OnEnd(UIPostGameFlowEndSignal _) { }

		public virtual FSMStatus Update() { }

	}

	private class RGamePredictJoiningGameState : FSMState<RGameSingleton>
	{
		[CompilerGenerated]
		private GameMode <GameMode>k__BackingField; //Field offset: 0x20
		private bool _hasFailed; //Field offset: 0x24
		private Nullable<GameMode> _joiningGameMode; //Field offset: 0x28

		public internal GameMode GameMode
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			internal set { } //Length: 4
		}

		public RGamePredictJoiningGameState() { }

		[CompilerGenerated]
		public GameMode get_GameMode() { }

		private void OnJoiningGame(JoiningGameSignal signal) { }

		private void OnPredictJoiningGameFailed(PredictJoiningGameFailedSignal _) { }

		[CompilerGenerated]
		internal void set_GameMode(GameMode value) { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class RGameReplayFileState : FSMState<RGameSingleton>
	{
		private CoroutineHandle _smokeTestHandle; //Field offset: 0x20

		public RGameReplayFileState() { }

		public virtual void TransitionIn() { }

		public virtual FSMStatus Update() { }

	}

	private class RGameReplaySmokeTestState : FSMState<RGameSingleton>
	{
		private CoroutineHandle _smokeTestHandle; //Field offset: 0x20

		public RGameReplaySmokeTestState() { }

		public virtual void TransitionIn() { }

		public virtual FSMStatus Update() { }

	}

	private class RGameTutorial01State : RGameTutorialState
	{
		[CompilerGenerated]
		private sealed class <StartFTUEInternal>d__16 : IEnumerator<Single>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private float <>2__current; //Field offset: 0x14
			public RGameTutorial01State <>4__this; //Field offset: 0x18

			private override float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 6
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 76
			}

			[DebuggerHidden]
			public <StartFTUEInternal>d__16(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		[CompilerGenerated]
		private sealed class <StartTutorialSequence>d__18 : IEnumerator<Single>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private float <>2__current; //Field offset: 0x14
			public RGameTutorial01State <>4__this; //Field offset: 0x18
			private AsyncOperationHandle<ObjectiveController> <ftueController>5__2; //Field offset: 0x20
			private IEnumerator<Single> <ftueLoadHandle>5__3; //Field offset: 0x40

			private override float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 6
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 76
			}

			[DebuggerHidden]
			public <StartTutorialSequence>d__18(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private CoroutineHandle _ftueStartHandle; //Field offset: 0x20
		private CoroutineHandle _tutorialCoroutine; //Field offset: 0x24
		private AsyncOperationHandle _cleanupHandle; //Field offset: 0x28
		private bool _postMatchUIComplete; //Field offset: 0x40
		private bool _tutorialSuccessfullyCompleted; //Field offset: 0x41
		private bool _tutorialCompleteMessageSent; //Field offset: 0x42
		private bool _forceRestartFTUE; //Field offset: 0x43
		private ObjectiveController _objectiveMainGo; //Field offset: 0x48
		private FrontServerIntegration _frontServer; //Field offset: 0x50

		public RGameTutorial01State() { }

		[CompilerGenerated]
		private bool <StartTutorialSequence>b__18_0() { }

		[CompilerGenerated]
		private bool <StartTutorialSequence>b__18_1() { }

		private AsyncOperationHandle CleanUpFTUE() { }

		private void CleanUpObjectiveController(ResetSystemsAndManagersSignal _) { }

		private void OnDisconnectQuitGame(DisconnectQuitGameSignal _) { }

		private void OnRestartFTUE(RestartFTUESignal _) { }

		private void Simulation_GamePresentationStartedUIFlow() { }

		private void Simulation_SimulationShutdownUIFlow(object _, SimulationShutdownEventArgs e) { }

		public void StartFTUE() { }

		[IteratorStateMachine(typeof(<StartFTUEInternal>d__16))]
		private IEnumerator<Single> StartFTUEInternal() { }

		[IteratorStateMachine(typeof(<StartTutorialSequence>d__18))]
		private IEnumerator<Single> StartTutorialSequence() { }

		private void StartTutorialTimeout(string reason) { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		private void UIPostGameFlow_OnEnd(UIPostGameFlowEndSignal _) { }

		public virtual FSMStatus Update() { }

	}

	private class RGameTutorial02State : RGameTutorialState
	{
		[CompilerGenerated]
		private sealed class <StartTutorial2Match>d__17 : IEnumerator<Single>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private float <>2__current; //Field offset: 0x14
			public RGameTutorial02State <>4__this; //Field offset: 0x18
			private AsyncOperationHandle<ObjectiveController> <ftueController>5__2; //Field offset: 0x20
			private IEnumerator<Single> <ftueLoadHandle>5__3; //Field offset: 0x40

			private override float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 6
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 76
			}

			[DebuggerHidden]
			public <StartTutorial2Match>d__17(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private bool _noticePopupDismissed; //Field offset: 0x20
		private bool _firstTry; //Field offset: 0x21
		private bool _postGameUIComplete; //Field offset: 0x22
		private bool _tutorialSuccessfullyCompleted; //Field offset: 0x23
		private bool _forceRestartFTUE; //Field offset: 0x24
		private bool _tutorialCompleteMessageSent; //Field offset: 0x25
		private AudioOwner _audioOwner; //Field offset: 0x28
		private CoroutineHandle _startTutorial2Coroutine; //Field offset: 0x30
		private AsyncOperationHandle _cleanupHandle; //Field offset: 0x38
		private ObjectiveController _objectiveMainGo; //Field offset: 0x50
		private TutorialBotMatchScreenVM _botMatchDialog; //Field offset: 0x58
		private FrontServerIntegration _frontServer; //Field offset: 0x60

		public RGameTutorial02State() { }

		[CompilerGenerated]
		private bool <StartTutorial2Match>b__17_0() { }

		[CompilerGenerated]
		private bool <StartTutorial2Match>b__17_1() { }

		private AsyncOperationHandle CleanUpFTUE() { }

		private void CleanUpObjectiveController(ResetSystemsAndManagersSignal _) { }

		private void HandleDialogContinue(UITutorialBotMatchDialogDismissSignal _) { }

		private void OnRestartFTUE(RestartFTUESignal _) { }

		private void ShowTutorial2Dialog() { }

		private void Simulation_GamePresentationStartedUIFlow() { }

		private void Simulation_SimulationShutdownUIFlow(object _, SimulationShutdownEventArgs e) { }

		[IteratorStateMachine(typeof(<StartTutorial2Match>d__17))]
		private IEnumerator<Single> StartTutorial2Match() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		private void UIPostGameFlow_OnEnd(UIPostGameFlowEndSignal _) { }

		public virtual FSMStatus Update() { }

	}

	internal abstract class RGameTutorialState : FSMState<RGameSingleton>
	{

		protected RGameTutorialState() { }

	}

	private static readonly Regex LogRegex; //Field offset: 0x0
	public static string SimLogCallbackMethodName; //Field offset: 0x8
	[CompilerGenerated]
	private NativePluginLoader <NativePluginLoader>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private AudioManager <AudioManager>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private RGameInstance <PlayerGameInstance>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ServiceManager <ServiceManager>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Replay <Replay>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private PlayerInputHandler <PlayerInputHandler>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private InputBindManager <InputBindManager>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private UnitSelector <UnitSelector>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private AnnouncerManager <AnnouncerManager>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private CustomGameLobbyManager <CustomGameLobbyManager>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private MapManager <MapManager>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private MinimapManager <MinimapManager>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private FogOfWarManager <FogOfWarManager>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private AmbienceManager <AmbienceManager>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private MusicManager <MusicManager>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private RangePreviewPool <RangePreviewPool>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Terminal <Terminal>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private CameraController <CameraController>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private CursorManager <CursorManager>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Camera <UICamera>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private AudioListenerControllable <AudioListenerControllable>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private UIMenuController <UIMenuController>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private UIDialogController <UIDialogController>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private UIGameController <UIGameController>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private UIPostGameController <UIPostGameController>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private UIPopupController <UIPopupController>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private UINotificationController <UINotificationController>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private IMenuSceneManager <MenuSceneManager>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private ScreenManager <ScreenManager>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private IDeckSelector <DeckSelector>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private LocalDeckStorage <LocalDeckStorage>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private Cosmetics <Cosmetics>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private ISteamManager <SteamManager>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly ArmyColorsManager <ArmyColorsManager>k__BackingField; //Field offset: 0x128
	public InGamePoolManagerList InGamePoolManagerList; //Field offset: 0x130
	public MinimapElementPool MinimapPool; //Field offset: 0x138
	public UnitPoolManager UnitPoolManager; //Field offset: 0x140
	public GameObjectPoolManager GameObjectPoolManager; //Field offset: 0x148
	[CompilerGenerated]
	private readonly PresentationComponentBuffers <PresentationComponentBuffers>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private FeatureToggles <FeatureToggles>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private AIProgram <AIProgram>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private TelemetryDataProvider <TelemetryDataProvider>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private ProfilerTimings <ProfilerTimings>k__BackingField; //Field offset: 0x170
	public UIPoolManager UIPoolManagerList; //Field offset: 0x178
	private AssetReference _preloadedFTUESceneAddress; //Field offset: 0x180
	public VisualEffectManager VisualEffectManager; //Field offset: 0x188
	public AudioSourceManager AudioSourceManager; //Field offset: 0x190
	public GameSettingsSO GlobalSettings; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private AIManager <AIManager>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private MockDataProvider <MockDataProvider>k__BackingField; //Field offset: 0x1A8
	public AssetReference GraphyPrefab; //Field offset: 0x1B0
	private GameObject _graphyGameObject; //Field offset: 0x1B8
	private GameModeConfig _devGameModeConfig; //Field offset: 0x1C0
	[SerializeField]
	private GameModeConfigList _availableGameModes; //Field offset: 0x1C8
	[SerializeField]
	private DevFlowGameTypes _devFlowGameTypes; //Field offset: 0x1D0
	[SerializeField]
	private GlobalConfigDefinition _globalConfig; //Field offset: 0x1D8
	[SerializeField]
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x1E0
	[SerializeField]
	private TutorialConfig _tutorialConfig; //Field offset: 0x1E8
	[SerializeField]
	private AutoQualitySetter _autoQualitySetter; //Field offset: 0x1F0
	[SerializeField]
	private GameModeConfigList _smokeTestGameModes; //Field offset: 0x1F8
	[SerializeField]
	private GameModeConfigList _playModeTestGameModes; //Field offset: 0x200
	[SerializeField]
	private GameModeConfigList _dpsTestGameModes; //Field offset: 0x208
	private EventHandleManager _eventHandleManager; //Field offset: 0x210
	private Dictionary<Int32, Object> _globalSharedCache; //Field offset: 0x218
	[CompilerGenerated]
	private readonly NavigationStack <NavigationStack>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly SimulationSignalEvents <SignalEvents>k__BackingField; //Field offset: 0x228
	private MenuFlowController _menuFlowController; //Field offset: 0x230
	[CompilerGenerated]
	private readonly SignalRouter <SignalRouter>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private MatchDataManager <MatchDataManager>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly TailoredUXManager <TailoredUXManager>k__BackingField; //Field offset: 0x248
	private MenuStaticGameDataProvider _menuStaticGameDataProvider; //Field offset: 0x250
	private CadenceManager _cadenceManager; //Field offset: 0x258
	private UnitAttackModifierDisplayCache _attackModifierDisplayCache; //Field offset: 0x260
	private SimTimeScheduler _simTimeScheduler; //Field offset: 0x268
	private UnitPresentationFactory _unitPresentationManager; //Field offset: 0x270
	private ICrashReporter _crashReporter; //Field offset: 0x278
	private bool _applicationIsQuitting; //Field offset: 0x280
	private CoroutineHandle _processUpdateHandle; //Field offset: 0x284
	private CoroutineHandle _processLateUpdateHandle; //Field offset: 0x288
	private CoroutineHandle _tutorialCoroutine; //Field offset: 0x28C
	private CoroutineHandle _returnToMainMenuflow; //Field offset: 0x290
	private IReleaseHandler[] _releaseHandlers; //Field offset: 0x298
	private IDestroyHandler[] _destroyHandlers; //Field offset: 0x2A0
	private RGameMainListenerStack _essentialListener; //Field offset: 0x2A8
	private FSM<RGameSingleton> _mainFSM; //Field offset: 0x2B0
	private RGameInitialState _rgameInitState; //Field offset: 0x2B8
	private RGameMainMenuState _rgameMainMenuState; //Field offset: 0x2C0
	private RGamePredictJoiningGameState _rgamePredictJoiningGameState; //Field offset: 0x2C8
	private RGameJoiningGameState _rgameJoiningGameState; //Field offset: 0x2D0
	private RGameLoadingGameState _rgameLoadingGameState; //Field offset: 0x2D8
	private RGameLoadingGameUIState _rgameLoadingGameUIState; //Field offset: 0x2E0
	private RGameInGameState _rgameInGameState; //Field offset: 0x2E8
	private RGamePostGameState _rgamePostGameState; //Field offset: 0x2F0
	private RGameTutorial01State _rgameTutorial01State; //Field offset: 0x2F8
	private RGameTutorial02State _rgameTutorial02State; //Field offset: 0x300
	private RGameReplayFileState _rgameReplayFileState; //Field offset: 0x308
	private RGameReplaySmokeTestState _rgameReplaySmokeTestState; //Field offset: 0x310
	private RGameAiSmokeTestState _rgameAiSmokeTestState; //Field offset: 0x318

	public private override AIManager AIManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public AIProgram AIProgram
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public private AmbienceManager AmbienceManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override AnnouncerManager AnnouncerManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override ArmyColorsManager ArmyColorsManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override AudioListenerControllable AudioListenerControllable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private AudioManager AudioManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public AutoQualitySetter AutoQualitySetter
	{
		 get { } //Length: 8
	}

	public private override CameraController CameraController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override IUIRoot CanvasUIRoot
	{
		 get { } //Length: 4
	}

	public override ClientGlobalConfigDefinition ClientGlobalConfig
	{
		 get { } //Length: 8
	}

	public private override Cosmetics Cosmetics
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private CursorManager CursorManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override CustomGameLobbyManager CustomGameLobbyManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override IDeckSelector DeckSelector
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override FeatureToggles FeatureToggles
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override FogOfWarManager FogOfWarManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override GlobalConfigDefinition GlobalConfig
	{
		 get { } //Length: 8
	}

	public private override InputBindManager InputBindManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override LocalDeckStorage LocalDeckStorage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override IMainStateProvider MainStateProvider
	{
		 get { } //Length: 4
	}

	public private override MapManager MapManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override MatchDataManager MatchDataManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override IMenuSceneManager MenuSceneManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private MinimapManager MinimapManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override MockDataProvider MockDataProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override MusicManager MusicManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private NativePluginLoader NativePluginLoader
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override NavigationStack NavigationStack
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private RGameInstance PlayerGameInstance
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override PlayerInputHandler PlayerInputHandler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override PresentationComponentBuffers PresentationComponentBuffers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IPresentationTime PresentationTime
	{
		 get { } //Length: 30
	}

	public private ProfilerTimings ProfilerTimings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override RangePreviewPool RangePreviewPool
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override Replay Replay
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override ScreenManager ScreenManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override ServiceManager ServiceManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SimulationSignalEvents SignalEvents
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SignalRouter SignalRouter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override ISteamManager SteamManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override TailoredUXManager TailoredUXManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private TelemetryDataProvider TelemetryDataProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private Terminal Terminal
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override Camera UICamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private UIDialogController UIDialogController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private UIGameController UIGameController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private UIMenuController UIMenuController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private UINotificationController UINotificationController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private UIPopupController UIPopupController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private UIPostGameController UIPostGameController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private override bool Uncapped.IGameDependenciesProvider.ApplicationQuitting
	{
		private get { } //Length: 8
	}

	private override AudioListenerControllable Uncapped.IGameDependenciesProvider.AudioListener
	{
		private get { } //Length: 8
	}

	private override IAudioManager Uncapped.IGameDependenciesProvider.AudioManager
	{
		private get { } //Length: 5
	}

	private override AudioSourceManager Uncapped.IGameDependenciesProvider.AudioSourceManager
	{
		private get { } //Length: 8
	}

	private override CadenceManager Uncapped.IGameDependenciesProvider.CadenceManager
	{
		private get { } //Length: 8
	}

	private override ICameraServiceProvider Uncapped.IGameDependenciesProvider.CameraServiceProvider
	{
		private get { } //Length: 8
	}

	private override ICrashReporter Uncapped.IGameDependenciesProvider.CrashReporter
	{
		private get { } //Length: 8
	}

	private override IDirectionalSectorQuery Uncapped.IGameDependenciesProvider.DirectionalSectorQuery
	{
		private get { } //Length: 27
	}

	private override EmoteSystem Uncapped.IGameDependenciesProvider.EmoteSystem
	{
		private get { } //Length: 27
	}

	private override EventHandleManager Uncapped.IGameDependenciesProvider.EventHandleManager
	{
		private get { } //Length: 8
	}

	private override IGameObjectPool Uncapped.IGameDependenciesProvider.GameObjectPool
	{
		private get { } //Length: 8
	}

	private override IUIRoot Uncapped.IGameDependenciesProvider.GameUIRoot
	{
		private get { } //Length: 8
	}

	private override Dictionary<Int32, Object> Uncapped.IGameDependenciesProvider.GlobalSharedCache
	{
		private get { } //Length: 8
	}

	private override KillStreakSystem Uncapped.IGameDependenciesProvider.KillStreakSystem
	{
		private get { } //Length: 27
	}

	private override MapSystem Uncapped.IGameDependenciesProvider.MapSystem
	{
		private get { } //Length: 27
	}

	private override IMaterialInstancePool Uncapped.IGameDependenciesProvider.MaterialInstancePool
	{
		private get { } //Length: 8
	}

	private override MinimapManager Uncapped.IGameDependenciesProvider.MinimapManager
	{
		private get { } //Length: 32
	}

	private override MinimapElementPool Uncapped.IGameDependenciesProvider.MinimapPool
	{
		private get { } //Length: 8
	}

	private override IUIPointerChecker Uncapped.IGameDependenciesProvider.PointerChecker
	{
		private get { } //Length: 30
	}

	private override IRepresentativeQuery Uncapped.IGameDependenciesProvider.RepresentativeQuery
	{
		private get { } //Length: 27
	}

	private override IScheduler Uncapped.IGameDependenciesProvider.Scheduler
	{
		private get { } //Length: 8
	}

	private override Simulation Uncapped.IGameDependenciesProvider.Simulation
	{
		private get { } //Length: 27
	}

	private override SpraySystem Uncapped.IGameDependenciesProvider.SpraySystem
	{
		private get { } //Length: 27
	}

	private override ISystemAccessor Uncapped.IGameDependenciesProvider.SystemAccessor
	{
		private get { } //Length: 5
	}

	private override TechSystem Uncapped.IGameDependenciesProvider.TechSystem
	{
		private get { } //Length: 27
	}

	private override UnitManager Uncapped.IGameDependenciesProvider.UnitManager
	{
		private get { } //Length: 27
	}

	private override VisualEffectManager Uncapped.IGameDependenciesProvider.VisualEffectManager
	{
		private get { } //Length: 8
	}

	private override IVisualEffectPool Uncapped.IGameDependenciesProvider.VisualEffectPool
	{
		private get { } //Length: 8
	}

	private override FSMState<RGameSingleton> Uncapped.IMainStateProvider.CurrentState
	{
		private get { } //Length: 70
	}

	private override DevFlowGameTypes Uncapped.UI.IGameSettingController.DevFlowGameTypes
	{
		private get { } //Length: 8
	}

	private override bool Uncapped.UI.IMenuDependenciesProvider.ApplicationQuitting
	{
		private get { } //Length: 8
	}

	private override IAudioManager Uncapped.UI.IMenuDependenciesProvider.AudioManager
	{
		private get { } //Length: 5
	}

	private override IGameSettingController Uncapped.UI.IMenuDependenciesProvider.GameSettingController
	{
		private get { } //Length: 4
	}

	private override IMenuFlowController Uncapped.UI.IMenuDependenciesProvider.MenuFlowController
	{
		private get { } //Length: 8
	}

	private override IStaticGameDataProvider Uncapped.UI.IMenuDependenciesProvider.StaticGameDataProvider
	{
		private get { } //Length: 8
	}

	private override TutorialConfig Uncapped.UI.IMenuDependenciesProvider.TutorialConfig
	{
		private get { } //Length: 8
	}

	private override IUIObjectPool Uncapped.UI.IMenuDependenciesProvider.UIObjectPool
	{
		private get { } //Length: 8
	}

	private override UnitAttackModifierDisplayCache Uncapped.UI.IMenuDependenciesProvider.UnitAttackModifierDisplayCache
	{
		private get { } //Length: 8
	}

	private override UnitPoolManager Uncapped.UI.IMenuDependenciesProvider.UnitPool
	{
		private get { } //Length: 8
	}

	private override Transform Uncapped.UI.IUIRoot.Root
	{
		private get { } //Length: 78
	}

	public private override UnitSelector UnitSelector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private static RGameSingleton() { }

	public RGameSingleton() { }

	[CompilerGenerated]
	private void <Init>b__319_0() { }

	protected virtual void Awake() { }

	[CompilerGenerated]
	public override AIManager get_AIManager() { }

	[CompilerGenerated]
	public AIProgram get_AIProgram() { }

	[CompilerGenerated]
	public AmbienceManager get_AmbienceManager() { }

	[CompilerGenerated]
	public override AnnouncerManager get_AnnouncerManager() { }

	[CompilerGenerated]
	public override ArmyColorsManager get_ArmyColorsManager() { }

	[CompilerGenerated]
	public override AudioListenerControllable get_AudioListenerControllable() { }

	[CompilerGenerated]
	public AudioManager get_AudioManager() { }

	public AutoQualitySetter get_AutoQualitySetter() { }

	[CompilerGenerated]
	public override CameraController get_CameraController() { }

	public override IUIRoot get_CanvasUIRoot() { }

	public override ClientGlobalConfigDefinition get_ClientGlobalConfig() { }

	[CompilerGenerated]
	public override Cosmetics get_Cosmetics() { }

	[CompilerGenerated]
	public CursorManager get_CursorManager() { }

	[CompilerGenerated]
	public override CustomGameLobbyManager get_CustomGameLobbyManager() { }

	[CompilerGenerated]
	public override IDeckSelector get_DeckSelector() { }

	[CompilerGenerated]
	public override FeatureToggles get_FeatureToggles() { }

	[CompilerGenerated]
	public override FogOfWarManager get_FogOfWarManager() { }

	public override GlobalConfigDefinition get_GlobalConfig() { }

	[CompilerGenerated]
	public override InputBindManager get_InputBindManager() { }

	[CompilerGenerated]
	public override LocalDeckStorage get_LocalDeckStorage() { }

	public override IMainStateProvider get_MainStateProvider() { }

	[CompilerGenerated]
	public override MapManager get_MapManager() { }

	[CompilerGenerated]
	public override MatchDataManager get_MatchDataManager() { }

	[CompilerGenerated]
	public override IMenuSceneManager get_MenuSceneManager() { }

	[CompilerGenerated]
	public MinimapManager get_MinimapManager() { }

	[CompilerGenerated]
	public override MockDataProvider get_MockDataProvider() { }

	[CompilerGenerated]
	public override MusicManager get_MusicManager() { }

	[CompilerGenerated]
	public NativePluginLoader get_NativePluginLoader() { }

	[CompilerGenerated]
	public override NavigationStack get_NavigationStack() { }

	[CompilerGenerated]
	public RGameInstance get_PlayerGameInstance() { }

	[CompilerGenerated]
	public override PlayerInputHandler get_PlayerInputHandler() { }

	[CompilerGenerated]
	public override PresentationComponentBuffers get_PresentationComponentBuffers() { }

	public override IPresentationTime get_PresentationTime() { }

	[CompilerGenerated]
	public ProfilerTimings get_ProfilerTimings() { }

	[CompilerGenerated]
	public override RangePreviewPool get_RangePreviewPool() { }

	[CompilerGenerated]
	public override Replay get_Replay() { }

	[CompilerGenerated]
	public override ScreenManager get_ScreenManager() { }

	[CompilerGenerated]
	public override ServiceManager get_ServiceManager() { }

	[CompilerGenerated]
	public SimulationSignalEvents get_SignalEvents() { }

	[CompilerGenerated]
	public override SignalRouter get_SignalRouter() { }

	[CompilerGenerated]
	public override ISteamManager get_SteamManager() { }

	[CompilerGenerated]
	public override TailoredUXManager get_TailoredUXManager() { }

	[CompilerGenerated]
	public TelemetryDataProvider get_TelemetryDataProvider() { }

	[CompilerGenerated]
	public Terminal get_Terminal() { }

	[CompilerGenerated]
	public override Camera get_UICamera() { }

	[CompilerGenerated]
	public UIDialogController get_UIDialogController() { }

	[CompilerGenerated]
	public UIGameController get_UIGameController() { }

	[CompilerGenerated]
	public UIMenuController get_UIMenuController() { }

	[CompilerGenerated]
	public UINotificationController get_UINotificationController() { }

	[CompilerGenerated]
	public UIPopupController get_UIPopupController() { }

	[CompilerGenerated]
	public UIPostGameController get_UIPostGameController() { }

	[CompilerGenerated]
	public override UnitSelector get_UnitSelector() { }

	public override GameModeConfig GetConfigForMode(GameMode gameMode) { }

	public GameConfig GetLocalGameConfig() { }

	protected void HandleApplicationQuit() { }

	private void Init() { }

	[Conditional("RGAME_SIM_DEBUG_RENDER")]
	private void InitializeAIDebugRenderer() { }

	[Conditional("RGAME_SIM_DEBUG_RENDER")]
	private void InitializeSimDebugRenderer() { }

	[MonoPInvokeCallback(typeof(LogCallBack))]
	private static void LogCallback(SimLogType type, string logMessage) { }

	protected void OnApplicationFocus(bool focus) { }

	protected void OnApplicationQuit() { }

	private void OnBuildReleaseChanged(BuildRelease buildRelease) { }

	protected virtual void OnDestroy() { }

	private void OnDisconnectQuitGame(DisconnectQuitGameSignal _) { }

	private void OnGameSpeedChanged(GameSpeedChangedSignal signal) { }

	private void OnPlayerJoined(SimPlayer player) { }

	[IteratorStateMachine(typeof(<ProcessLateUpdate>d__316))]
	protected IEnumerator<Single> ProcessLateUpdate() { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__315))]
	protected IEnumerator<Single> ProcessUpdate() { }

	private void ReportMemoryStatus(string preAmble) { }

	public void ResetBetweenGames() { }

	public void ResetPresentation() { }

	private void ResetSystemsAndManagers(ResetMode resetMode) { }

	private void ReturnToMainMenuFlow() { }

	[IteratorStateMachine(typeof(<RunSmokeTestReplayUpdate>d__332))]
	private IEnumerator<Single> RunSmokeTestReplayUpdate(String[] replayFiles) { }

	[CompilerGenerated]
	private void set_AIManager(AIManager value) { }

	[CompilerGenerated]
	public void set_AIProgram(AIProgram value) { }

	[CompilerGenerated]
	private void set_AmbienceManager(AmbienceManager value) { }

	[CompilerGenerated]
	private void set_AnnouncerManager(AnnouncerManager value) { }

	[CompilerGenerated]
	private void set_AudioListenerControllable(AudioListenerControllable value) { }

	[CompilerGenerated]
	private void set_AudioManager(AudioManager value) { }

	[CompilerGenerated]
	private void set_CameraController(CameraController value) { }

	[CompilerGenerated]
	private void set_Cosmetics(Cosmetics value) { }

	[CompilerGenerated]
	private void set_CursorManager(CursorManager value) { }

	[CompilerGenerated]
	private void set_CustomGameLobbyManager(CustomGameLobbyManager value) { }

	[CompilerGenerated]
	private void set_DeckSelector(IDeckSelector value) { }

	[CompilerGenerated]
	private void set_FeatureToggles(FeatureToggles value) { }

	[CompilerGenerated]
	private void set_FogOfWarManager(FogOfWarManager value) { }

	[CompilerGenerated]
	private void set_InputBindManager(InputBindManager value) { }

	[CompilerGenerated]
	private void set_LocalDeckStorage(LocalDeckStorage value) { }

	[CompilerGenerated]
	private void set_MapManager(MapManager value) { }

	[CompilerGenerated]
	private void set_MatchDataManager(MatchDataManager value) { }

	[CompilerGenerated]
	private void set_MenuSceneManager(IMenuSceneManager value) { }

	[CompilerGenerated]
	private void set_MinimapManager(MinimapManager value) { }

	[CompilerGenerated]
	private void set_MockDataProvider(MockDataProvider value) { }

	[CompilerGenerated]
	private void set_MusicManager(MusicManager value) { }

	[CompilerGenerated]
	private void set_NativePluginLoader(NativePluginLoader value) { }

	[CompilerGenerated]
	private void set_PlayerGameInstance(RGameInstance value) { }

	[CompilerGenerated]
	private void set_PlayerInputHandler(PlayerInputHandler value) { }

	[CompilerGenerated]
	private void set_ProfilerTimings(ProfilerTimings value) { }

	[CompilerGenerated]
	private void set_RangePreviewPool(RangePreviewPool value) { }

	[CompilerGenerated]
	private void set_Replay(Replay value) { }

	[CompilerGenerated]
	private void set_ScreenManager(ScreenManager value) { }

	[CompilerGenerated]
	private void set_ServiceManager(ServiceManager value) { }

	[CompilerGenerated]
	private void set_SteamManager(ISteamManager value) { }

	[CompilerGenerated]
	private void set_TelemetryDataProvider(TelemetryDataProvider value) { }

	[CompilerGenerated]
	private void set_Terminal(Terminal value) { }

	[CompilerGenerated]
	private void set_UICamera(Camera value) { }

	[CompilerGenerated]
	private void set_UIDialogController(UIDialogController value) { }

	[CompilerGenerated]
	private void set_UIGameController(UIGameController value) { }

	[CompilerGenerated]
	private void set_UIMenuController(UIMenuController value) { }

	[CompilerGenerated]
	private void set_UINotificationController(UINotificationController value) { }

	[CompilerGenerated]
	private void set_UIPopupController(UIPopupController value) { }

	[CompilerGenerated]
	private void set_UIPostGameController(UIPostGameController value) { }

	[CompilerGenerated]
	private void set_UnitSelector(UnitSelector value) { }

	public override void SetDevGameModeConfig(GameModeConfig modeConfig) { }

	private bool ShouldCapture(int startFrame, int endFrame) { }

	private void Simulation_GameCreatedEvent(object _, GameCreatedEventArgs args) { }

	private void Simulation_GamePresentationStartedUIFlow() { }

	private void Simulation_SimulationShutdownEvent(object _, SimulationShutdownEventArgs e) { }

	public void TryRunStartInitialState(AssetReference ftuePreloadScene) { }

	private override bool Uncapped.IGameDependenciesProvider.get_ApplicationQuitting() { }

	private override AudioListenerControllable Uncapped.IGameDependenciesProvider.get_AudioListener() { }

	private override IAudioManager Uncapped.IGameDependenciesProvider.get_AudioManager() { }

	private override AudioSourceManager Uncapped.IGameDependenciesProvider.get_AudioSourceManager() { }

	private override CadenceManager Uncapped.IGameDependenciesProvider.get_CadenceManager() { }

	private override ICameraServiceProvider Uncapped.IGameDependenciesProvider.get_CameraServiceProvider() { }

	private override ICrashReporter Uncapped.IGameDependenciesProvider.get_CrashReporter() { }

	private override IDirectionalSectorQuery Uncapped.IGameDependenciesProvider.get_DirectionalSectorQuery() { }

	private override EmoteSystem Uncapped.IGameDependenciesProvider.get_EmoteSystem() { }

	private override EventHandleManager Uncapped.IGameDependenciesProvider.get_EventHandleManager() { }

	private override IGameObjectPool Uncapped.IGameDependenciesProvider.get_GameObjectPool() { }

	private override IUIRoot Uncapped.IGameDependenciesProvider.get_GameUIRoot() { }

	private override Dictionary<Int32, Object> Uncapped.IGameDependenciesProvider.get_GlobalSharedCache() { }

	private override KillStreakSystem Uncapped.IGameDependenciesProvider.get_KillStreakSystem() { }

	private override MapSystem Uncapped.IGameDependenciesProvider.get_MapSystem() { }

	private override IMaterialInstancePool Uncapped.IGameDependenciesProvider.get_MaterialInstancePool() { }

	private override MinimapManager Uncapped.IGameDependenciesProvider.get_MinimapManager() { }

	private override MinimapElementPool Uncapped.IGameDependenciesProvider.get_MinimapPool() { }

	private override IUIPointerChecker Uncapped.IGameDependenciesProvider.get_PointerChecker() { }

	private override IRepresentativeQuery Uncapped.IGameDependenciesProvider.get_RepresentativeQuery() { }

	private override IScheduler Uncapped.IGameDependenciesProvider.get_Scheduler() { }

	private override Simulation Uncapped.IGameDependenciesProvider.get_Simulation() { }

	private override SpraySystem Uncapped.IGameDependenciesProvider.get_SpraySystem() { }

	private override ISystemAccessor Uncapped.IGameDependenciesProvider.get_SystemAccessor() { }

	private override TechSystem Uncapped.IGameDependenciesProvider.get_TechSystem() { }

	private override UnitManager Uncapped.IGameDependenciesProvider.get_UnitManager() { }

	private override VisualEffectManager Uncapped.IGameDependenciesProvider.get_VisualEffectManager() { }

	private override IVisualEffectPool Uncapped.IGameDependenciesProvider.get_VisualEffectPool() { }

	private override FSMState<RGameSingleton> Uncapped.IMainStateProvider.get_CurrentState() { }

	private override DevFlowGameTypes Uncapped.UI.IGameSettingController.get_DevFlowGameTypes() { }

	private override bool Uncapped.UI.IMenuDependenciesProvider.get_ApplicationQuitting() { }

	private override IAudioManager Uncapped.UI.IMenuDependenciesProvider.get_AudioManager() { }

	private override IGameSettingController Uncapped.UI.IMenuDependenciesProvider.get_GameSettingController() { }

	private override IMenuFlowController Uncapped.UI.IMenuDependenciesProvider.get_MenuFlowController() { }

	private override IStaticGameDataProvider Uncapped.UI.IMenuDependenciesProvider.get_StaticGameDataProvider() { }

	private override TutorialConfig Uncapped.UI.IMenuDependenciesProvider.get_TutorialConfig() { }

	private override IUIObjectPool Uncapped.UI.IMenuDependenciesProvider.get_UIObjectPool() { }

	private override UnitAttackModifierDisplayCache Uncapped.UI.IMenuDependenciesProvider.get_UnitAttackModifierDisplayCache() { }

	private override UnitPoolManager Uncapped.UI.IMenuDependenciesProvider.get_UnitPool() { }

	private override IUIRoot Uncapped.UI.IMenuDependenciesProvider.GetCanvasRoot(CanvasType layer) { }

	private override Transform Uncapped.UI.IUIRoot.get_Root() { }

}

