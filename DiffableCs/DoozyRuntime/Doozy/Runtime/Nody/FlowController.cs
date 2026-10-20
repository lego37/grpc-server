namespace Doozy.Runtime.Nody;

[AddComponentMenu("Nody/Flow Controller")]
public class FlowController : MonoBehaviour, IUseMultiplayerInfo
{
	[CompilerGenerated]
	private sealed class <InitializeFlow>d__73 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FlowController <>4__this; //Field offset: 0x20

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
		public <InitializeFlow>d__73(int <>1__state) { }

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

	[SerializeField]
	private bool DontDestroyOnSceneChange; //Field offset: 0x20
	[SerializeField]
	private FlowGraph Flow; //Field offset: 0x28
	[SerializeField]
	private FlowType FlowType; //Field offset: 0x30
	[SerializeField]
	private ControllerBehaviour OnEnableBehaviour; //Field offset: 0x34
	[SerializeField]
	private ControllerBehaviour OnDisableBehaviour; //Field offset: 0x38
	[SerializeField]
	private UnityEvent OnStart; //Field offset: 0x40
	[SerializeField]
	private UnityEvent OnStop; //Field offset: 0x48
	[SerializeField]
	private UnityEvent OnPause; //Field offset: 0x50
	[SerializeField]
	private UnityEvent OnResume; //Field offset: 0x58
	[SerializeField]
	private UnityEvent OnBackFlow; //Field offset: 0x60
	[SerializeField]
	private MultiplayerInfo MultiplayerInfo; //Field offset: 0x68
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x70

	public bool dontDestroyOnSceneChange
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public FlowGraph flow
	{
		 get { } //Length: 5
	}

	public FlowType flowType
	{
		 get { } //Length: 4
	}

	public override bool hasMultiplayerInfo
	{
		 get { } //Length: 202
	}

	public private bool initialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public bool isValid
	{
		 get { } //Length: 418
	}

	public override MultiplayerInfo multiplayerInfo
	{
		 get { } //Length: 5
	}

	public static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	public UnityEvent onBackFlow
	{
		 get { } //Length: 268
	}

	public ControllerBehaviour onDisableBehaviour
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public ControllerBehaviour onEnableBehaviour
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public UnityEvent onPause
	{
		 get { } //Length: 268
	}

	public UnityEvent onResume
	{
		 get { } //Length: 268
	}

	public UnityEvent onStart
	{
		 get { } //Length: 268
	}

	public UnityEvent onStop
	{
		 get { } //Length: 268
	}

	public int playerIndex
	{
		 get { } //Length: 172
	}

	public FlowController() { }

	protected override void Awake() { }

	private void FixedUpdate() { }

	public bool get_dontDestroyOnSceneChange() { }

	public FlowGraph get_flow() { }

	public FlowType get_flowType() { }

	public override bool get_hasMultiplayerInfo() { }

	[CompilerGenerated]
	public bool get_initialized() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public bool get_isValid() { }

	public override MultiplayerInfo get_multiplayerInfo() { }

	public static bool get_multiplayerMode() { }

	public UnityEvent get_onBackFlow() { }

	public ControllerBehaviour get_onDisableBehaviour() { }

	public ControllerBehaviour get_onEnableBehaviour() { }

	public UnityEvent get_onPause() { }

	public UnityEvent get_onResume() { }

	public UnityEvent get_onStart() { }

	public UnityEvent get_onStop() { }

	public int get_playerIndex() { }

	[IteratorStateMachine(typeof(<InitializeFlow>d__73))]
	private IEnumerator InitializeFlow() { }

	private void LateUpdate() { }

	protected override void OnBackFlowTriggered() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnPauseFlow() { }

	protected override void OnResumeFlow() { }

	protected override void OnStartFlow() { }

	protected override void OnStopFlow() { }

	public void PauseFlow() { }

	public void ResetFlow() { }

	public void RestartFlow() { }

	public void ResumeFlow() { }

	protected override void RunBehavior(ControllerBehaviour behaviour) { }

	public void set_dontDestroyOnSceneChange(bool value) { }

	[CompilerGenerated]
	private void set_initialized(bool value) { }

	public void set_onDisableBehaviour(ControllerBehaviour value) { }

	public void set_onEnableBehaviour(ControllerBehaviour value) { }

	public void SetActiveNode(FlowNode node, FlowPort fromPort = null) { }

	public void SetActiveNodeById(string nodeId) { }

	public void SetActiveNodeByName(string nodeName) { }

	public void SetFlowGraph(FlowGraph graph) { }

	public override void SetMultiplayerInfo(MultiplayerInfo reference) { }

	public void StartFlow() { }

	public void StopFlow() { }

	private void Update() { }

}

