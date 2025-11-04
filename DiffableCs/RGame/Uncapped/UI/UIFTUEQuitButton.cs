namespace Uncapped.UI;

public class UIFTUEQuitButton : UIObject, IInjectGameDependencies
{
	[SerializeField]
	private ShowUIObjectComponent _quitToDesktopConfirmation; //Field offset: 0x38
	[SerializeField]
	private ShowUIObjectComponent _quitToMainMenuConfirmation; //Field offset: 0x40
	private Simulation _simulation; //Field offset: 0x48
	private SignalRouter _signalRouter; //Field offset: 0x50
	private AccountService _accountService; //Field offset: 0x58

	public UIFTUEQuitButton() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	public void OnShowConfirmation() { }

	public void QuitToDesktop() { }

	public void QuitToMainMenu() { }

}

