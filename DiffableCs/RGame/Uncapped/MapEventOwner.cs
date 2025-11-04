namespace Uncapped;

[RequireComponent(typeof(EventOwnerComponent))]
public class MapEventOwner : MonoBehaviour, IInjectGameDependencies
{
	protected EventOwnerComponent _eventOwnerComponent; //Field offset: 0x20
	protected IGameDependenciesProvider _dependencies; //Field offset: 0x28
	protected EventHandleManager _eventHandleManager; //Field offset: 0x30

	public MapEventOwner() { }

	public override void Init(uint armyId) { }

	public override void Init() { }

	public override void Release() { }

	protected void TriggerEvent(IUnitEventData eventData) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

}

