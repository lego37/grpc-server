namespace Uncapped.UI;

public class MatchVSAIButtonVM : ViewModel, IInjectMenuDependencies
{
	[SerializeField]
	private GameMode _gameModeSelection; //Field offset: 0x50
	private IGameSettingController _gameSettingController; //Field offset: 0x58
	private ServiceManager _serviceManager; //Field offset: 0x60

	public MatchVSAIButtonVM() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void OnMatch1VSAIButtonClicked(bool initiatedFromDeckEditScreen) { }

	public void OnMatch1VSAIDeckEditScreenButtonClicked() { }

	public void OnMatch1VSAIMainScreenButtonClicked() { }

}

