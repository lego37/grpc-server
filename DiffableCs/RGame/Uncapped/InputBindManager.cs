namespace Uncapped;

public class InputBindManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InputActionMap, IEnumerable`1<InputAction>> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<InputAction> <RemoveAllBindingOverridesOnPlayerInputActions>b__15_0(InputActionMap x) { }

	}

	private class BindingState : FSMState<InputBindManager>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public BindingState <>4__this; //Field offset: 0x10
			public InputAction input; //Field offset: 0x18

			public <>c__DisplayClass0_0() { }

			internal void <TransitionIn>b__0(RebindingOperation operation) { }

			internal void <TransitionIn>b__1(RebindingOperation _) { }

			internal void <TransitionIn>b__2(RebindingOperation _) { }

		}


		public BindingState() { }

		private void CleanUp() { }

		private bool HasExcludedPathMatch(InputControl path) { }

		public virtual void TransitionIn() { }

		public virtual FSMStatus Update() { }

	}

	private class IdleState : FSMState<InputBindManager>
	{

		public IdleState() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private FSM<InputBindManager> _fsm; //Field offset: 0x10
	private IdleState _idleState; //Field offset: 0x18
	private BindingState _bindingState; //Field offset: 0x20
	private bool _wasEnabled; //Field offset: 0x28
	private InputAction _activeBindingAction; //Field offset: 0x30
	private IntKey<InputActionPanelMapping> _activeBindingInputActionIntKey; //Field offset: 0x38
	private int _activeIndex; //Field offset: 0x3C
	private int _endIndex; //Field offset: 0x40
	private Action _completeCallBack; //Field offset: 0x48
	private readonly String[] _excludePaths; //Field offset: 0x50
	private RebindingOperation _rebindingOperation; //Field offset: 0x58
	private InputActionPanelMappingTable _inputActionPanelMappingTable; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68

	public InputBindManager() { }

	public void CancelBinding() { }

	public void Init(IGameDependenciesProvider gamedeps) { }

	public void ProcessUpdate() { }

	public void RemoveAllBindingOverridesOnPlayerInputActions() { }

	public void RequestBinding(InputAction actionToBind, Action onComplete, int subIndexStart = 0, int subIndexEnd = 0) { }

	public void RequestBindingByIntKey(IntKey<InputActionPanelMapping> inputActionIntKey, Action onComplete, int subIndexStart = 0, int subIndexEnd = 0) { }

}

