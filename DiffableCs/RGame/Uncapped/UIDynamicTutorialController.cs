namespace Uncapped;

public class UIDynamicTutorialController : MonoBehaviour, IObjectiveController
{
	[CompilerGenerated]
	private sealed class <ObjectiveCoroutine>d__39 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIDynamicTutorialController <>4__this; //Field offset: 0x20
		private Enumerator<DynamicObjectiveRuntime> <>7__wrap1; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <ObjectiveCoroutine>d__39(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <TutorialTipsCoroutine>d__41 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIDynamicTutorialController <>4__this; //Field offset: 0x20
		private TutorialTipGroupRuntime <activeGroup>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <TutorialTipsCoroutine>d__41(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <UpdateObjectiveInProgress>d__38 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DynamicObjectiveRuntime activeObjective; //Field offset: 0x20
		public UIDynamicTutorialController <>4__this; //Field offset: 0x28
		private ObjectiveDefinition[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <UpdateObjectiveInProgress>d__38(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <UpdateTutorialTipInProgress>d__40 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DynamicTutorialTipDefinition activeTip; //Field offset: 0x20
		public UIDynamicTutorialController <>4__this; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <UpdateTutorialTipInProgress>d__40(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private ObjectiveOwner _owner; //Field offset: 0x20
	public TextMeshProUGUI Title; //Field offset: 0x28
	public List<DynamicObjectiveDefinition> Objectives; //Field offset: 0x30
	public List<DynamicTutorialTipGroupDefinition> TutorialTipGroups; //Field offset: 0x38
	public IntKey<ColorType> TaskColor; //Field offset: 0x40
	public IntKey<ColorType> TaskCompleteColor; //Field offset: 0x44
	public AudioContainer TaskCompleteSFX; //Field offset: 0x48
	public TutorialTargetPopup TutorialTargetPopups; //Field offset: 0x50
	private IGameDependenciesProvider _deps; //Field offset: 0x58
	private AsyncOperationHandle<GameObject> _selfReference; //Field offset: 0x60
	private List<DynamicObjectiveRuntime> _objectivesRuntime; //Field offset: 0x80
	private List<TutorialTipGroupRuntime> _tutorialTipGroupRuntime; //Field offset: 0x88
	private ActiveObjectiveInstance _activeInstance; //Field offset: 0x90
	private ActiveTutorialTipInstance _activeTutorialInstance; //Field offset: 0x98
	private Camera _uicamera; //Field offset: 0xA0
	private Canvas _rootCanvas; //Field offset: 0xA8
	private EventHandleManager _eventHandleManager; //Field offset: 0xB0
	private Simulation _simulation; //Field offset: 0xB8
	private bool _gameStarted; //Field offset: 0xC0
	private Coroutine _objectiveCoroutine; //Field offset: 0xC8
	private Coroutine _tutorialTipsCoroutine; //Field offset: 0xD0

	public IGameDependenciesProvider Deps
	{
		 get { } //Length: 5
	}

	public override IntKey<AlertEventRequirementElement> FTUEIntroAnnouncerEvent
	{
		 get { } //Length: 82
	}

	private override AbilityGroup Uncapped.ObjectiveFramework.IObjectiveController.BuildExpansionAbilityGroup
	{
		private get { } //Length: 3
	}

	private override IntKey<ColorType> Uncapped.ObjectiveFramework.IObjectiveController.TaskColor
	{
		private get { } //Length: 4
	}

	private override IntKey<ColorType> Uncapped.ObjectiveFramework.IObjectiveController.TaskCompleteColor
	{
		private get { } //Length: 4
	}

	private override AudioContainer Uncapped.ObjectiveFramework.IObjectiveController.TaskCompleteSFX
	{
		private get { } //Length: 5
	}

	private override GameObject Uncapped.ObjectiveFramework.IObjectiveController.UIController
	{
		private get { } //Length: 78
	}

	public UIDynamicTutorialController() { }

	public void CleanUp() { }

	public IGameDependenciesProvider get_Deps() { }

	public override IntKey<AlertEventRequirementElement> get_FTUEIntroAnnouncerEvent() { }

	public void Init(IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps, AsyncOperationHandle<GameObject> selfReference) { }

	protected void LateUpdate() { }

	[IteratorStateMachine(typeof(<ObjectiveCoroutine>d__39))]
	protected IEnumerator ObjectiveCoroutine() { }

	private void OnGameIntroComplete(GameIntroCompletedSignal _) { }

	[IteratorStateMachine(typeof(<TutorialTipsCoroutine>d__41))]
	protected IEnumerator TutorialTipsCoroutine() { }

	private override AbilityGroup Uncapped.ObjectiveFramework.IObjectiveController.get_BuildExpansionAbilityGroup() { }

	private override IntKey<ColorType> Uncapped.ObjectiveFramework.IObjectiveController.get_TaskColor() { }

	private override IntKey<ColorType> Uncapped.ObjectiveFramework.IObjectiveController.get_TaskCompleteColor() { }

	private override AudioContainer Uncapped.ObjectiveFramework.IObjectiveController.get_TaskCompleteSFX() { }

	private override GameObject Uncapped.ObjectiveFramework.IObjectiveController.get_UIController() { }

	private override void Uncapped.ObjectiveFramework.IObjectiveController.StartMission(string _) { }

	[IteratorStateMachine(typeof(<UpdateObjectiveInProgress>d__38))]
	internal IEnumerator UpdateObjectiveInProgress(DynamicObjectiveRuntime activeObjective) { }

	[IteratorStateMachine(typeof(<UpdateTutorialTipInProgress>d__40))]
	internal IEnumerator UpdateTutorialTipInProgress(DynamicTutorialTipDefinition activeTip) { }

}

