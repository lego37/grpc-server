namespace Uncapped.UI;

public class CustomGameStatusPanelVM : UIObject, IInjectMenuDependencies
{
	private CustomGameLobbyManager _customGameLobbyManager; //Field offset: 0x38
	private IMenuFlowController _menuFlowController; //Field offset: 0x40

	public CustomGameStatusPanelVM() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnLeaveGame() { }

	public void OnReturnToLobby() { }

}

