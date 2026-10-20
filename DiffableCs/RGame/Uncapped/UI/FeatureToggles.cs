namespace Uncapped.UI;

public class FeatureToggles : IObservableModel
{
	public const BuildRelease UI3DBuildRelease = 5; //Field offset: 0x0
	private AccountService _accountService; //Field offset: 0x10
	private ServerFlags _serverFlags; //Field offset: 0x18
	[CompilerGenerated]
	private BuildRelease <BuildRelease>k__BackingField; //Field offset: 0x20
	private Action _featureTogglesChanged; //Field offset: 0x28
	public ObservableValue<Boolean> Is3dUIEnabled; //Field offset: 0x30

	public bool AreCustomGamesEnabled
	{
		 get { } //Length: 27
	}

	public private BuildRelease BuildRelease
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool Is2v2Enabled
	{
		 get { } //Length: 27
	}

	public bool IsSpectatingEnabled
	{
		 get { } //Length: 27
	}

	public FeatureToggles(BuildRelease buildRelease, AccountService accountService) { }

	public bool get_AreCustomGamesEnabled() { }

	[CompilerGenerated]
	public BuildRelease get_BuildRelease() { }

	public bool get_Is2v2Enabled() { }

	public bool get_IsSpectatingEnabled() { }

	public void HandleApplicationQuit() { }

	internal static bool Is3DUIReleasedBy(BuildRelease buildRelease) { }

	[CompilerGenerated]
	private void set_BuildRelease(BuildRelease value) { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

	private void UpdateBuildRelease(BuildRelease buildRelease) { }

	private void UpdateServerFlags(ServerFlags serverFlags) { }

}

