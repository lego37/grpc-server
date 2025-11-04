namespace Doozy.Runtime.Nody;

public class FlowPort
{
	[SerializeField]
	private string NodeId; //Field offset: 0x10
	[SerializeField]
	private string PortId; //Field offset: 0x18
	[SerializeField]
	private PortDirection Direction; //Field offset: 0x20
	[SerializeField]
	private PortCapacity Capacity; //Field offset: 0x24
	[SerializeField]
	private List<String> Connections; //Field offset: 0x28
	[SerializeField]
	private string Value; //Field offset: 0x30
	[SerializeField]
	private Type m_ValueType; //Field offset: 0x38
	[SerializeField]
	private string ValueTypeQualifiedName; //Field offset: 0x40
	[SerializeField]
	private bool CanBeDeleted; //Field offset: 0x48
	[SerializeField]
	private bool CanBeReordered; //Field offset: 0x49
	[CompilerGenerated]
	private UnityAction<FlowDirection> <ping>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private UnityAction <refreshPortEditor>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private UnityAction <refreshPortView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private UnityAction<FlowPort> <onConnected>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private UnityAction<FlowPort> <onDisconnected>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private FlowNode <node>k__BackingField; //Field offset: 0x78

	public bool acceptsMultipleConnections
	{
		 get { } //Length: 8
	}

	public bool acceptsOnlyOneConnection
	{
		 get { } //Length: 8
	}

	public internal bool canBeDeleted
	{
		 get { } //Length: 5
		internal set { } //Length: 4
	}

	public internal bool canBeReordered
	{
		 get { } //Length: 5
		internal set { } //Length: 4
	}

	public internal PortCapacity capacity
	{
		 get { } //Length: 4
		internal set { } //Length: 4
	}

	public List<String> connections
	{
		 get { } //Length: 5
	}

	public internal PortDirection direction
	{
		 get { } //Length: 4
		internal set { } //Length: 4
	}

	public string firstConnection
	{
		 get { } //Length: 63
	}

	public bool isConnected
	{
		 get { } //Length: 69
	}

	public bool isInput
	{
		 get { } //Length: 8
	}

	public bool isOutput
	{
		 get { } //Length: 8
	}

	public FlowNode node
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public internal string nodeId
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public UnityAction<FlowPort> onConnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityAction<FlowPort> onDisconnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityAction<FlowDirection> ping
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public string portId
	{
		 get { } //Length: 5
	}

	public UnityAction refreshPortEditor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityAction refreshPortView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public string value
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public private Type valueType
	{
		 get { } //Length: 278
		private set { } //Length: 281
	}

	private string valueTypeQualifiedName
	{
		private get { } //Length: 5
		private set { } //Length: 297
	}

	public FlowPort(FlowPort other) { }

	public FlowPort(FlowNode node, PortDirection direction, PortCapacity capacity) { }

	public FlowPort() { }

	public bool get_acceptsMultipleConnections() { }

	public bool get_acceptsOnlyOneConnection() { }

	public bool get_canBeDeleted() { }

	public bool get_canBeReordered() { }

	public PortCapacity get_capacity() { }

	public List<String> get_connections() { }

	public PortDirection get_direction() { }

	public string get_firstConnection() { }

	public bool get_isConnected() { }

	public bool get_isInput() { }

	public bool get_isOutput() { }

	[CompilerGenerated]
	public FlowNode get_node() { }

	public string get_nodeId() { }

	[CompilerGenerated]
	public UnityAction<FlowPort> get_onConnected() { }

	[CompilerGenerated]
	public UnityAction<FlowPort> get_onDisconnected() { }

	[CompilerGenerated]
	public UnityAction<FlowDirection> get_ping() { }

	public string get_portId() { }

	[CompilerGenerated]
	public UnityAction get_refreshPortEditor() { }

	[CompilerGenerated]
	public UnityAction get_refreshPortView() { }

	public string get_value() { }

	public Type get_valueType() { }

	private string get_valueTypeQualifiedName() { }

	public ScriptableObject GetScriptableObjectValue(ScriptableObject targetScriptableObject) { }

	public T GetValue() { }

	internal void set_canBeDeleted(bool value) { }

	internal void set_canBeReordered(bool value) { }

	internal void set_capacity(PortCapacity value) { }

	internal void set_direction(PortDirection value) { }

	[CompilerGenerated]
	public void set_node(FlowNode value) { }

	internal void set_nodeId(string value) { }

	[CompilerGenerated]
	public void set_onConnected(UnityAction<FlowPort> value) { }

	[CompilerGenerated]
	public void set_onDisconnected(UnityAction<FlowPort> value) { }

	[CompilerGenerated]
	public void set_ping(UnityAction<FlowDirection> value) { }

	[CompilerGenerated]
	public void set_refreshPortEditor(UnityAction value) { }

	[CompilerGenerated]
	public void set_refreshPortView(UnityAction value) { }

	public void set_value(string value) { }

	private void set_valueType(Type value) { }

	private void set_valueTypeQualifiedName(string value) { }

	public FlowPort SetValue(T data) { }

}

