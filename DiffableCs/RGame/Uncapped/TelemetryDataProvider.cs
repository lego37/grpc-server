namespace Uncapped;

public class TelemetryDataProvider : MonoBehaviour, IInjectGameDependencies
{
	[CompilerGenerated]
	private EmoteSystem <EmoteSystem>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private AnalyticsUIActions <AnalyticsUIActions>k__BackingField; //Field offset: 0x28
	public DebugClientStatTracker FPSTracker; //Field offset: 0x30
	public DebugClientStatTracker RTTTrackerSeconds; //Field offset: 0x38

	public private AnalyticsUIActions AnalyticsUIActions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private EmoteSystem EmoteSystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public TelemetryDataProvider() { }

	[CompilerGenerated]
	public AnalyticsUIActions get_AnalyticsUIActions() { }

	[CompilerGenerated]
	public EmoteSystem get_EmoteSystem() { }

	[CompilerGenerated]
	private void set_AnalyticsUIActions(AnalyticsUIActions value) { }

	[CompilerGenerated]
	private void set_EmoteSystem(EmoteSystem value) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

}

