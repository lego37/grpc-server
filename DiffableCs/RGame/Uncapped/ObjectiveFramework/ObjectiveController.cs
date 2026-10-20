namespace Uncapped.ObjectiveFramework;

[CreateAssetMenu(fileName = "ObjectiveController", menuName = "ObjectiveFramework/ObjectiveController")]
public class ObjectiveController : ScriptableObject, IObjectiveController
{
	[CompilerGenerated]
	private sealed class <Init>d__27 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public ObjectiveController <>4__this; //Field offset: 0x18
		public IGameDependenciesProvider gameDeps; //Field offset: 0x20
		public IMenuDependenciesProvider menuDeps; //Field offset: 0x28
		public IGameInstance game; //Field offset: 0x30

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
		public <Init>d__27(int <>1__state) { }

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
	private sealed class <ProcessLateUpdate>d__28 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public ObjectiveController <>4__this; //Field offset: 0x18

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
		public <ProcessLateUpdate>d__28(int <>1__state) { }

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

	public AssetReference UIConvasController; //Field offset: 0x18
	public MissionDefinition MissionDef; //Field offset: 0x20
	private AsyncOperationHandle<GameObject> _uiControllerHandle; //Field offset: 0x28
	private AsyncOperationHandle<AudioContainer> _taskCompleteSFX; //Field offset: 0x48
	private PlaybackContextHandle _musicPlaybackcontext; //Field offset: 0x68
	private ObjectiveOwner _objectiveOwner; //Field offset: 0x70
	private IGameDependenciesProvider _gameDeps; //Field offset: 0x78
	private Camera _uiCamera; //Field offset: 0x80
	private StateMachine _stateMachine; //Field offset: 0x88
	private bool _loadingFinished; //Field offset: 0x90
	private CoroutineHandle _processUpdateHandle; //Field offset: 0x94
	public AbilityGroup BuildExpansionAbilityGroup; //Field offset: 0x98
	public IntKey<AlertEventRequirementElement> FTUEIntroAnnouncerEvent; //Field offset: 0xA0

	public StateMachine StateMachine
	{
		 get { } //Length: 8
	}

	public override AudioContainer TaskCompleteSFX
	{
		 get { } //Length: 63
	}

	public override GameObject UIController
	{
		 get { } //Length: 63
	}

	private override AbilityGroup Uncapped.ObjectiveFramework.IObjectiveController.BuildExpansionAbilityGroup
	{
		private get { } //Length: 8
	}

	private override IntKey<AlertEventRequirementElement> Uncapped.ObjectiveFramework.IObjectiveController.FTUEIntroAnnouncerEvent
	{
		private get { } //Length: 7
	}

	private override IntKey<ColorType> Uncapped.ObjectiveFramework.IObjectiveController.TaskColor
	{
		private get { } //Length: 26
	}

	private override IntKey<ColorType> Uncapped.ObjectiveFramework.IObjectiveController.TaskCompleteColor
	{
		private get { } //Length: 26
	}

	public ObjectiveController() { }

	public void CleanUp() { }

	public void EndMission() { }

	public void FinishedLoading() { }

	public void ForceStart() { }

	private void GameIntroCompleted(GameIntroCompletedSignal arg) { }

	public StateMachine get_StateMachine() { }

	public override AudioContainer get_TaskCompleteSFX() { }

	public override GameObject get_UIController() { }

	[IteratorStateMachine(typeof(<Init>d__27))]
	public IEnumerator<Single> Init(IGameDependenciesProvider gameDeps, IMenuDependenciesProvider menuDeps, IGameInstance game) { }

	[IteratorStateMachine(typeof(<ProcessLateUpdate>d__28))]
	protected IEnumerator<Single> ProcessLateUpdate() { }

	public override void StartMission(string eventName) { }

	private override AbilityGroup Uncapped.ObjectiveFramework.IObjectiveController.get_BuildExpansionAbilityGroup() { }

	private override IntKey<AlertEventRequirementElement> Uncapped.ObjectiveFramework.IObjectiveController.get_FTUEIntroAnnouncerEvent() { }

	private override IntKey<ColorType> Uncapped.ObjectiveFramework.IObjectiveController.get_TaskColor() { }

	private override IntKey<ColorType> Uncapped.ObjectiveFramework.IObjectiveController.get_TaskCompleteColor() { }

}

