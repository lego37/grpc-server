namespace Uncapped.UI;

public class SeasonProgressVM : ViewModel<SeasonRuntime>, IInjectMenuDependencies
{
	private ServiceManager _serviceManager; //Field offset: 0x58
	private int _seasonId; //Field offset: 0x60
	private TimeSpan _seasonRemainingDays; //Field offset: 0x68

	public int SeasonId
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public TimeSpan SeasonRemainingDays
	{
		 get { } //Length: 5
		 set { } //Length: 133
	}

	public SeasonProgressVM() { }

	public int get_SeasonId() { }

	public TimeSpan get_SeasonRemainingDays() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public void set_SeasonId(int value) { }

	public void set_SeasonRemainingDays(TimeSpan value) { }

}

