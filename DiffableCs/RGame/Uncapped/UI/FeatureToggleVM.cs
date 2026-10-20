namespace Uncapped.UI;

public class FeatureToggleVM : ViewModel<FeatureToggles>, IInjectMenuDependencies
{
	private FeatureToggles _featureToggles; //Field offset: 0x58
	private BuildRelease _currentRelease; //Field offset: 0x60

	public private BuildRelease CurrentRelease
	{
		 get { } //Length: 4
		private set { } //Length: 362
	}

	public bool Is3DUIEnabled
	{
		 get { } //Length: 15
	}

	public bool ReleasesForNextFest
	{
		 get { } //Length: 17
	}

	public bool ReleasesInCbt3
	{
		 get { } //Length: 17
	}

	public bool ReleasesInOB
	{
		 get { } //Length: 17
	}

	public bool ReleasesPostOB
	{
		 get { } //Length: 17
	}

	public FeatureToggleVM() { }

	public BuildRelease get_CurrentRelease() { }

	public bool get_Is3DUIEnabled() { }

	public bool get_ReleasesForNextFest() { }

	public bool get_ReleasesInCbt3() { }

	public bool get_ReleasesInOB() { }

	public bool get_ReleasesPostOB() { }

	public virtual void Initialize() { }

	protected virtual void RefreshViewModel() { }

	private void set_CurrentRelease(BuildRelease value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

