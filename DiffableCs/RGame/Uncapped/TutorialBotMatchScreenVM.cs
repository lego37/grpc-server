namespace Uncapped;

public class TutorialBotMatchScreenVM : ViewModel<TutorialBotMatchScreenModel>, IInjectMenuDependencies
{
	private DialogueState _textDisplay; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60

	public private DialogueState TextDisplay
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public TutorialBotMatchScreenVM() { }

	public DialogueState get_TextDisplay() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnContinue() { }

	protected virtual void RefreshViewModel() { }

	private void set_TextDisplay(DialogueState value) { }

}

