namespace Uncapped;

public class ResourceBuildingEventCreator : MonoBehaviour, IReleaseHandler, IInitializeHandler, IInjectGameDependencies
{
	private Unit _unit; //Field offset: 0x20
	private UnitManager _unitManager; //Field offset: 0x28
	[Tooltip("Like a timeline event, this happen when Resource Unit is out of resources")]
	public IntKey<PresentationLabel> ExhaustedPresentationLabel; //Field offset: 0x30

	public ResourceBuildingEventCreator() { }

	protected void Awake() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	public void UnitManager_OnResourcesDepleted(object sender, UnitResourceEventArgs e) { }

}

