namespace Unity.VisualScripting;

public abstract class NesterStateTransition : StateTransition, INesterStateTransition, IStateTransition, IGraphElementWithDebugData, IGraphElement, IGraphItem, INotifiedCollectionItem, IDisposable, IPrewarmable, IAotStubbable, IIdentifiable, IAnalyticsIdentifiable, IConnection<IState, IState>, IGraphNesterElement, IGraphParentElement, IGraphParent, IGraphNester
{
	[CompilerGenerated]
	private GraphNest<TGraph, TMacro> <nest>k__BackingField; //Field offset: 0x0

	[DoNotSerialize]
	public virtual IEnumerable<ISerializationDependency> deserializationDependencies
	{
		 get { } //Length: 42
	}

	[Serialize]
	public private GraphNest<TGraph, TMacro> nest
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	private override IGraphNest Unity.VisualScripting.IGraphNester.nest
	{
		private get { } //Length: 5
	}

	[DoNotSerialize]
	private override IGraph Unity.VisualScripting.IGraphParent.childGraph
	{
		private get { } //Length: 42
	}

	[DoNotSerialize]
	private override bool Unity.VisualScripting.IGraphParent.isSerializationRoot
	{
		private get { } //Length: 30
	}

	[DoNotSerialize]
	private override object Unity.VisualScripting.IGraphParent.serializedObject
	{
		private get { } //Length: 27
	}

	protected NesterStateTransition`2() { }

	protected NesterStateTransition`2(IState source, IState destination) { }

	protected void CopyFrom(NesterStateTransition<TGraph, TMacro> source) { }

	public abstract TGraph DefaultGraph() { }

	public virtual IEnumerable<ISerializationDependency> get_deserializationDependencies() { }

	[CompilerGenerated]
	public GraphNest<TGraph, TMacro> get_nest() { }

	public virtual IEnumerable<Object> GetAotStubs(HashSet<Object> visited) { }

	[CompilerGenerated]
	private void set_nest(GraphNest<TGraph, TMacro> value) { }

	private override IGraphNest Unity.VisualScripting.IGraphNester.get_nest() { }

	private override void Unity.VisualScripting.IGraphNester.InstantiateNest() { }

	private override void Unity.VisualScripting.IGraphNester.UninstantiateNest() { }

	private override IGraph Unity.VisualScripting.IGraphParent.DefaultGraph() { }

	private override IGraph Unity.VisualScripting.IGraphParent.get_childGraph() { }

	private override bool Unity.VisualScripting.IGraphParent.get_isSerializationRoot() { }

	private override object Unity.VisualScripting.IGraphParent.get_serializedObject() { }

}

