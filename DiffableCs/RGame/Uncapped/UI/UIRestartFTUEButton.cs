namespace Uncapped.UI;

public class UIRestartFTUEButton : UIObject, IInjectGameDependencies
{
	private SignalRouter _signalRouter; //Field offset: 0x38

	public UIRestartFTUEButton() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	public void RestartSerializedCallback() { }

}

