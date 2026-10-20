namespace Uncapped;

public class CapacityComponent : MonoBehaviour, IInjectGameDependencies, IInitializeHandler, IReleaseHandler
{
	[SerializeField]
	private CapacityBarView _prefab; //Field offset: 0x20
	[CompilerGenerated]
	private CapacityBarView <CapacityView>k__BackingField; //Field offset: 0x28
	private SignalRouter _router; //Field offset: 0x30

	public private CapacityBarView CapacityView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public CapacityComponent() { }

	protected void Awake() { }

	[CompilerGenerated]
	public CapacityBarView get_CapacityView() { }

	[CompilerGenerated]
	private void set_CapacityView(CapacityBarView value) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

