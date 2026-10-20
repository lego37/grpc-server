namespace Unity.VisualScripting;

public interface IStateTransition : IGraphElementWithDebugData, IGraphElement, IGraphItem, INotifiedCollectionItem, IDisposable, IPrewarmable, IAotStubbable, IIdentifiable, IAnalyticsIdentifiable, IConnection<IState, IState>
{

	public void Branch(Flow flow) { }

	public void OnEnter(Flow flow) { }

	public void OnExit(Flow flow) { }

}

