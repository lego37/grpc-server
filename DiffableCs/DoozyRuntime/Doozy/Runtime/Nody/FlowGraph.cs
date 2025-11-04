namespace Doozy.Runtime.Nody;

[CreateAssetMenu(menuName = "Doozy/Flow Graph", fileName = "Flow Graph", order = -1000)]
public class FlowGraph : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FlowNode, Boolean> <>9__45_0; //Field offset: 0x8
		public static Action<FlowNode> <>9__82_0; //Field offset: 0x10
		public static Func<GraphHistory, Boolean> <>9__89_0; //Field offset: 0x18
		public static Converter<FlowNode, FlowNode> <>9__104_0; //Field offset: 0x20
		public static Func<FlowNode, Boolean> <>9__108_0; //Field offset: 0x28
		public static Func<FlowNode, Boolean> <>9__109_0; //Field offset: 0x30
		public static Func<FlowNode, Boolean> <>9__110_0; //Field offset: 0x38
		public static Func<FlowPort, Boolean> <>9__114_1; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal FlowNode <Clone>b__104_0(FlowNode n) { }

		internal bool <get_globalNodes>b__45_0(FlowNode node) { }

		internal bool <GetEnterNode>b__109_0(FlowNode n) { }

		internal bool <GetExitNode>b__110_0(FlowNode n) { }

		internal bool <GetPortById>b__114_1(FlowPort port) { }

		internal bool <GetStartNode>b__108_0(FlowNode n) { }

		internal bool <GoBack>b__89_0(GraphHistory item) { }

		internal void <ResetGraph>b__82_0(FlowNode n) { }

	}

	[CompilerGenerated]
	private sealed class <>c__113
	{
		public static readonly <>c__113<T> <>9; //Field offset: 0x0
		public static Func<FlowNode, Boolean> <>9__113_0; //Field offset: 0x0

		private static <>c__113`1() { }

		public <>c__113`1() { }

		internal bool <GetNodeByType>b__113_0(FlowNode node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass106_0
	{
		public string nodeId; //Field offset: 0x10

		public <>c__DisplayClass106_0() { }

		internal bool <ContainsNodeById>b__0(FlowNode node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass107_0
	{
		public string nodeName; //Field offset: 0x10

		public <>c__DisplayClass107_0() { }

		internal bool <ContainsNodeByName>b__0(FlowNode node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass111_0
	{
		public string nodeName; //Field offset: 0x10

		public <>c__DisplayClass111_0() { }

		internal bool <GetNodeByName>b__0(FlowNode node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_0
	{
		public string nodeId; //Field offset: 0x10

		public <>c__DisplayClass112_0() { }

		internal bool <GetNodeById>b__0(FlowNode node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass114_0
	{
		public string portId; //Field offset: 0x10

		public <>c__DisplayClass114_0() { }

		internal FlowPort <GetPortById>b__0(FlowNode node) { }

	}

	private struct GraphHistory
	{
		[CompilerGenerated]
		private FlowNode <previousActiveNode>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private FlowPort <previousActivePort>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private FlowNode <activeNode>k__BackingField; //Field offset: 0x10

		public FlowNode activeNode
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public FlowNode previousActiveNode
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public FlowPort previousActivePort
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public GraphHistory(FlowNode previousActiveNode, FlowPort previousActivePort, FlowNode activeNode) { }

		[CompilerGenerated]
		[IsReadOnly]
		public FlowNode get_activeNode() { }

		[CompilerGenerated]
		[IsReadOnly]
		public FlowNode get_previousActiveNode() { }

		[CompilerGenerated]
		[IsReadOnly]
		public FlowPort get_previousActivePort() { }

		[CompilerGenerated]
		public void set_activeNode(FlowNode value) { }

		[CompilerGenerated]
		public void set_previousActiveNode(FlowNode value) { }

		[CompilerGenerated]
		public void set_previousActivePort(FlowPort value) { }

	}

	[SerializeField]
	public Vector3 EditorPosition; //Field offset: 0x18
	[SerializeField]
	public Vector3 EditorScale; //Field offset: 0x24
	[SerializeField]
	private string Id; //Field offset: 0x30
	[SerializeField]
	private string GraphName; //Field offset: 0x38
	[SerializeField]
	private string GraphDescription; //Field offset: 0x40
	[SerializeField]
	private bool IsSubGraph; //Field offset: 0x48
	[SerializeField]
	protected GraphState GraphState; //Field offset: 0x4C
	public GraphStateEvent OnStateChanged; //Field offset: 0x50
	public UnityEvent OnStart; //Field offset: 0x58
	public UnityEvent OnStop; //Field offset: 0x60
	public UnityEvent OnPause; //Field offset: 0x68
	public UnityEvent OnResume; //Field offset: 0x70
	public UnityEvent OnBackFlow; //Field offset: 0x78
	[SerializeField]
	private List<FlowNode> Nodes; //Field offset: 0x80
	[SerializeField]
	private FlowNode RootNode; //Field offset: 0x88
	[SerializeField]
	private FlowNode ActiveNode; //Field offset: 0x90
	[CompilerGenerated]
	private FlowNode <previousActiveNode>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private FlowPort <previousActivePort>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private FlowGraph <activeSubGraph>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private FlowGraph <parentGraph>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private FlowController <controller>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Action ActiveNodeChanged; //Field offset: 0xC0
	[CompilerGenerated]
	private Stack<GraphHistory> <history>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private HashSet<FlowNode> <tempNodesSet>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private HashSet<FlowPort> <tempPortsSet>k__BackingField; //Field offset: 0xD8

	public event Action ActiveNodeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public private FlowNode activeNode
	{
		 get { } //Length: 8
		private set { } //Length: 82
	}

	public private FlowGraph activeSubGraph
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public internal FlowController controller
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public static int defaultPlayerIndex
	{
		 get { } //Length: 67
	}

	internal Vector3 editorPosition
	{
		internal get { } //Length: 19
		internal set { } //Length: 16
	}

	internal Vector3 editorScale
	{
		internal get { } //Length: 19
		internal set { } //Length: 16
	}

	public IEnumerable<FlowNode> globalNodes
	{
		 get { } //Length: 355
	}

	public string graphDescription
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string graphName
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public GraphState graphState
	{
		 get { } //Length: 4
		 set { } //Length: 85
	}

	private Stack<GraphHistory> history
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public string id
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public List<FlowPort> inputPorts
	{
		 get { } //Length: 490
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public bool isSubGraph
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	public private List<FlowNode> nodes
	{
		 get { } //Length: 8
		private set { } //Length: 82
	}

	public List<FlowPort> outputPorts
	{
		 get { } //Length: 490
	}

	public private FlowGraph parentGraph
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public List<FlowPort> ports
	{
		 get { } //Length: 534
	}

	public private FlowNode previousActiveNode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private FlowPort previousActivePort
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public FlowNode rootNode
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	private HashSet<FlowNode> tempNodesSet
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private HashSet<FlowPort> tempPortsSet
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public FlowGraph() { }

	[CompilerGenerated]
	private void <CleanGraph>b__83_0(FlowNode n) { }

	[CompilerGenerated]
	private bool <CleanGraph>b__83_1(string otherPortId) { }

	[CompilerGenerated]
	private bool <CleanGraph>b__83_2(string otherPortId) { }

	[CompilerGenerated]
	public void add_ActiveNodeChanged(Action value) { }

	private void CleanGraph() { }

	public void ClearHistory() { }

	public FlowGraph Clone() { }

	public bool ContainsNode(FlowNode node) { }

	public bool ContainsNodeById(string nodeId) { }

	public bool ContainsNodeByName(string nodeName) { }

	public void FixedUpdate() { }

	public FlowNode get_activeNode() { }

	[CompilerGenerated]
	public FlowGraph get_activeSubGraph() { }

	[CompilerGenerated]
	public FlowController get_controller() { }

	public static int get_defaultPlayerIndex() { }

	internal Vector3 get_editorPosition() { }

	internal Vector3 get_editorScale() { }

	public IEnumerable<FlowNode> get_globalNodes() { }

	public string get_graphDescription() { }

	public string get_graphName() { }

	public GraphState get_graphState() { }

	[CompilerGenerated]
	private Stack<GraphHistory> get_history() { }

	public string get_id() { }

	public List<FlowPort> get_inputPorts() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public bool get_isSubGraph() { }

	public static bool get_multiplayerMode() { }

	public List<FlowNode> get_nodes() { }

	public List<FlowPort> get_outputPorts() { }

	[CompilerGenerated]
	public FlowGraph get_parentGraph() { }

	public List<FlowPort> get_ports() { }

	[CompilerGenerated]
	public FlowNode get_previousActiveNode() { }

	[CompilerGenerated]
	public FlowPort get_previousActivePort() { }

	public FlowNode get_rootNode() { }

	[CompilerGenerated]
	private HashSet<FlowNode> get_tempNodesSet() { }

	[CompilerGenerated]
	private HashSet<FlowPort> get_tempPortsSet() { }

	public EnterNode GetEnterNode() { }

	public ExitNode GetExitNode() { }

	public T GetLastActiveNodeByType() { }

	public FlowNode GetNodeById(string nodeId) { }

	public FlowNode GetNodeByName(string nodeName) { }

	public List<T> GetNodeByType() { }

	public FlowPort GetPortById(string portId) { }

	public StartNode GetStartNode() { }

	public void GoBack() { }

	public void GoBack(int playerIndex) { }

	public void LateUpdate() { }

	public void Pause() { }

	[CompilerGenerated]
	public void remove_ActiveNodeChanged(Action value) { }

	internal void ResetEditorSettings() { }

	public void ResetGraph() { }

	public void Restart() { }

	public void Resume() { }

	private void set_activeNode(FlowNode value) { }

	[CompilerGenerated]
	private void set_activeSubGraph(FlowGraph value) { }

	[CompilerGenerated]
	internal void set_controller(FlowController value) { }

	internal void set_editorPosition(Vector3 value) { }

	internal void set_editorScale(Vector3 value) { }

	public void set_graphDescription(string value) { }

	public void set_graphName(string value) { }

	public void set_graphState(GraphState value) { }

	[CompilerGenerated]
	private void set_history(Stack<GraphHistory> value) { }

	public void set_id(string value) { }

	public void set_isSubGraph(bool value) { }

	private void set_nodes(List<FlowNode> value) { }

	[CompilerGenerated]
	private void set_parentGraph(FlowGraph value) { }

	[CompilerGenerated]
	private void set_previousActiveNode(FlowNode value) { }

	[CompilerGenerated]
	private void set_previousActivePort(FlowPort value) { }

	public void set_rootNode(FlowNode value) { }

	[CompilerGenerated]
	private void set_tempNodesSet(HashSet<FlowNode> value) { }

	[CompilerGenerated]
	private void set_tempPortsSet(HashSet<FlowPort> value) { }

	public void SetActiveNode(FlowNode node, FlowPort fromPort = null) { }

	public void SetActiveNodeByNodeId(string nodeId) { }

	public void SetActiveNodeByNodeName(string nodeName) { }

	public void SetPaused(bool paused) { }

	public void Start() { }

	public void StartGlobalNodes() { }

	public void Stop() { }

	public override void StopGlobalNodes() { }

	public void Update() { }

	public void UpdateNodes() { }

}

