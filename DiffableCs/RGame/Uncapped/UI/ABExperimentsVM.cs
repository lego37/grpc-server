namespace Uncapped.UI;

public class ABExperimentsVM : ViewModel<ABetterChoiceExperiments>, IInjectMenuDependencies
{
	private AccountService _accountService; //Field offset: 0x58
	private bool _showPracticeVsAIButton; //Field offset: 0x60

	public private bool ShowPracticeVsAIButton
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public ABExperimentsVM() { }

	public bool get_ShowPracticeVsAIButton() { }

	public virtual void Initialize() { }

	protected virtual void RefreshViewModel() { }

	private void set_ShowPracticeVsAIButton(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

