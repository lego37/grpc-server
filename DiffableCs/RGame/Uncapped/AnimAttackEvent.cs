namespace Uncapped;

public class AnimAttackEvent : MonoBehaviour, IInjectGameDependencies, IInjectEventOwner
{
	[SerializeReference]
	private IUnitEventData _eventData; //Field offset: 0x20
	private Unit _unit; //Field offset: 0x28
	private IEventOwner _eventOwner; //Field offset: 0x30
	private IGameDependenciesProvider _gameDeps; //Field offset: 0x38

	public IUnitEventData EventDataForConversion
	{
		 get { } //Length: 5
	}

	public AnimAttackEvent() { }

	protected void Awake() { }

	public IUnitEventData get_EventDataForConversion() { }

	public void PlayAttackEvent() { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

}

