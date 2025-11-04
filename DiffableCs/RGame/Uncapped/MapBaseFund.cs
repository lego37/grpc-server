namespace Uncapped;

public class MapBaseFund : MonoBehaviour, IMapLocalArmyPerspective
{
	private enum ExpansionSetupOrder
	{
		First = 0,
		Second = 1,
		Third = 2,
		Fourth = 3,
		Fifth = 4,
		Sixth = 5,
		Seventh = 6,
		Eighth = 7,
	}

	[SerializeField]
	private ArmySetupId _armyPosition; //Field offset: 0x20
	[SerializeField]
	private bool _isHQ; //Field offset: 0x24
	[SerializeField]
	private ExpansionSetupOrder _expansionOrder; //Field offset: 0x28
	[CompilerGenerated]
	private IReadOnlyCollection<Ore> <Ore>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private IReadOnlyCollection<SpawnWorkerProgressBarComponent> <SpawnWorkerProgressBars>k__BackingField; //Field offset: 0x38

	public int ExpansionOrder
	{
		 get { } //Length: 4
	}

	public bool IsHQ
	{
		 get { } //Length: 5
	}

	public private IReadOnlyCollection<Ore> Ore
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private IReadOnlyCollection<SpawnWorkerProgressBarComponent> SpawnWorkerProgressBars
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private override ArmySetupId Uncapped.IMapLocalArmyPerspective.ArmyPosition
	{
		private get { } //Length: 4
	}

	public MapBaseFund() { }

	public int get_ExpansionOrder() { }

	public bool get_IsHQ() { }

	[CompilerGenerated]
	public IReadOnlyCollection<Ore> get_Ore() { }

	[CompilerGenerated]
	public IReadOnlyCollection<SpawnWorkerProgressBarComponent> get_SpawnWorkerProgressBars() { }

	public void Init() { }

	[CompilerGenerated]
	private void set_Ore(IReadOnlyCollection<Ore> value) { }

	[CompilerGenerated]
	private void set_SpawnWorkerProgressBars(IReadOnlyCollection<SpawnWorkerProgressBarComponent> value) { }

	private override ArmySetupId Uncapped.IMapLocalArmyPerspective.get_ArmyPosition() { }

}

