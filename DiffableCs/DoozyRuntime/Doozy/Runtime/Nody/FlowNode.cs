namespace Doozy.Runtime.Nody;

public abstract class FlowNode : ScriptableObject
{
	[SerializeField]
	private string FlowGraphId; //Field offset: 0x18
	[CompilerGenerated]
	private FlowGraph <flowGraph>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private string NodeId; //Field offset: 0x28
	[SerializeField]
	private NodeType NodeType; //Field offset: 0x30
	[SerializeField]
	private string NodeName; //Field offset: 0x38
	[SerializeField]
	private string NodeDescription; //Field offset: 0x40
	[SerializeField]
	private List<FlowPort> InputPorts; //Field offset: 0x48
	[SerializeField]
	private List<FlowPort> OutputPorts; //Field offset: 0x50
	[SerializeField]
	private bool RunUpdate; //Field offset: 0x58
	[SerializeField]
	private bool RunFixedUpdate; //Field offset: 0x59
	[SerializeField]
	private bool RunLateUpdate; //Field offset: 0x5A
	[SerializeField]
	protected NodeState NodeState; //Field offset: 0x5C
	[CompilerGenerated]
	private UnityAction<NodeState> <onStateChanged>k__BackingField; //Field offset: 0x60
	[SerializeField]
	private bool CanBeDeleted; //Field offset: 0x68
	[SerializeField]
	private bool Passthrough; //Field offset: 0x69
	[SerializeField]
	private bool ClearGraphHistory; //Field offset: 0x6A
	[SerializeField]
	private Vector2 Position; //Field offset: 0x6C
	public bool DisableSelfTransitions; //Field offset: 0x74
	[CompilerGenerated]
	private UnityAction<FlowDirection> <ping>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private UnityAction <refreshNodeEditor>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private UnityAction <refreshNodeView>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private UnityAction <onEnter>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private UnityAction <onExit>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private UnityAction <onStart>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private UnityAction <onStop>k__BackingField; //Field offset: 0xA8

	public internal bool canBeDeleted
	{
		 get { } //Length: 5
		internal set { } //Length: 4
	}

	public bool clearGraphHistory
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public List<String> connections
	{
		 get { } //Length: 232
	}

	public FlowPort firstInputPort
	{
		 get { } //Length: 63
	}

	public FlowPort firstOutputPort
	{
		 get { } //Length: 63
	}

	public internal FlowGraph flowGraph
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public internal string flowGraphId
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public List<String> inputConnections
	{
		 get { } //Length: 490
	}

	public internal List<FlowPort> inputPorts
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public FlowPort lastInputPort
	{
		 get { } //Length: 63
	}

	public FlowPort lastOutputPort
	{
		 get { } //Length: 63
	}

	public override int minNumberOfInputPorts
	{
		 get { } //Length: 3
	}

	public override int minNumberOfOutputPorts
	{
		 get { } //Length: 3
	}

	public bool multiplayerMode
	{
		 get { } //Length: 115
	}

	public internal string nodeDescription
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public internal string nodeId
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public internal string nodeName
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public NodeState nodeState
	{
		 get { } //Length: 4
		 set { } //Length: 25
	}

	public NodeType nodeType
	{
		 get { } //Length: 4
	}

	public UnityAction onEnter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityAction onExit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityAction onStart
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityAction<NodeState> onStateChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityAction onStop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public List<String> outputConnections
	{
		 get { } //Length: 490
	}

	public internal List<FlowPort> outputPorts
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public bool passthrough
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public UnityAction<FlowDirection> ping
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public int playerIndex
	{
		 get { } //Length: 41
	}

	public List<FlowPort> ports
	{
		 get { } //Length: 214
	}

	public internal Vector2 position
	{
		 get { } //Length: 19
		internal set { } //Length: 5
	}

	public UnityAction refreshNodeEditor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityAction refreshNodeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public bool runFixedUpdate
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool runLateUpdate
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool runUpdate
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public override bool showClearGraphHistoryInEditor
	{
		 get { } //Length: 3
	}

	public override bool showPassthroughInEditor
	{
		 get { } //Length: 3
	}

	protected FlowNode(NodeType type) { }

	public override FlowPort AddInputPort(PortCapacity capacity = 1) { }

	public override FlowPort AddOutputPort(PortCapacity capacity = 0) { }

	public override FlowPort AddPort(PortDirection direction, PortCapacity capacity) { }

	public override FlowNode Clone() { }

	public override void FixedUpdate() { }

	public bool get_canBeDeleted() { }

	public bool get_clearGraphHistory() { }

	public List<String> get_connections() { }

	public FlowPort get_firstInputPort() { }

	public FlowPort get_firstOutputPort() { }

	[CompilerGenerated]
	public FlowGraph get_flowGraph() { }

	public string get_flowGraphId() { }

	public List<String> get_inputConnections() { }

	public List<FlowPort> get_inputPorts() { }

	public FlowPort get_lastInputPort() { }

	public FlowPort get_lastOutputPort() { }

	public override int get_minNumberOfInputPorts() { }

	public override int get_minNumberOfOutputPorts() { }

	public bool get_multiplayerMode() { }

	public string get_nodeDescription() { }

	public string get_nodeId() { }

	public string get_nodeName() { }

	public NodeState get_nodeState() { }

	public NodeType get_nodeType() { }

	[CompilerGenerated]
	public UnityAction get_onEnter() { }

	[CompilerGenerated]
	public UnityAction get_onExit() { }

	[CompilerGenerated]
	public UnityAction get_onStart() { }

	[CompilerGenerated]
	public UnityAction<NodeState> get_onStateChanged() { }

	[CompilerGenerated]
	public UnityAction get_onStop() { }

	public List<String> get_outputConnections() { }

	public List<FlowPort> get_outputPorts() { }

	public bool get_passthrough() { }

	[CompilerGenerated]
	public UnityAction<FlowDirection> get_ping() { }

	public int get_playerIndex() { }

	public List<FlowPort> get_ports() { }

	public Vector2 get_position() { }

	[CompilerGenerated]
	public UnityAction get_refreshNodeEditor() { }

	[CompilerGenerated]
	public UnityAction get_refreshNodeView() { }

	public bool get_runFixedUpdate() { }

	public bool get_runLateUpdate() { }

	public bool get_runUpdate() { }

	public override bool get_showClearGraphHistoryInEditor() { }

	public override bool get_showPassthroughInEditor() { }

	protected override void GoToNextNode(FlowPort outputPort) { }

	public override void LateUpdate() { }

	public override void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	public override void OnExit(bool goingBackwards = false) { }

	public override void ResetNode() { }

	internal void set_canBeDeleted(bool value) { }

	public void set_clearGraphHistory(bool value) { }

	[CompilerGenerated]
	internal void set_flowGraph(FlowGraph value) { }

	internal void set_flowGraphId(string value) { }

	internal void set_inputPorts(List<FlowPort> value) { }

	internal void set_nodeDescription(string value) { }

	internal void set_nodeId(string value) { }

	internal void set_nodeName(string value) { }

	public void set_nodeState(NodeState value) { }

	[CompilerGenerated]
	public void set_onEnter(UnityAction value) { }

	[CompilerGenerated]
	public void set_onExit(UnityAction value) { }

	[CompilerGenerated]
	public void set_onStart(UnityAction value) { }

	[CompilerGenerated]
	public void set_onStateChanged(UnityAction<NodeState> value) { }

	[CompilerGenerated]
	public void set_onStop(UnityAction value) { }

	internal void set_outputPorts(List<FlowPort> value) { }

	public void set_passthrough(bool value) { }

	[CompilerGenerated]
	public void set_ping(UnityAction<FlowDirection> value) { }

	internal void set_position(Vector2 value) { }

	[CompilerGenerated]
	public void set_refreshNodeEditor(UnityAction value) { }

	[CompilerGenerated]
	public void set_refreshNodeView(UnityAction value) { }

	public void set_runFixedUpdate(bool value) { }

	public void set_runLateUpdate(bool value) { }

	public void set_runUpdate(bool value) { }

	public override void Start() { }

	public override void Stop() { }

	public override void Update() { }

}

