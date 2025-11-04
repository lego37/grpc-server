namespace Uncapped.UI;

public class LoadingTooltipVM : ViewModel, IInjectGameDependencies
{
	private LoadingTooltips _loadingTooltips; //Field offset: 0x50
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x58
	private string _localizedTooltip; //Field offset: 0x60

	public string LocalizedTooltip
	{
		 get { } //Length: 5
		 set { } //Length: 145
	}

	public LoadingTooltipVM() { }

	public string get_LocalizedTooltip() { }

	public virtual void Initialize() { }

	public void set_LocalizedTooltip(string value) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	public void UpdateTooltip() { }

}

