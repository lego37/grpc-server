namespace Uncapped.UI;

public class LegendaryLootBoxProgressVM : ViewModel<SeasonRuntime>, IInjectMenuDependencies
{
	private ServiceManager _serviceManager; //Field offset: 0x58
	private uint _legendaryChestShardCount; //Field offset: 0x60
	private uint _legendaryChestShardRequirement; //Field offset: 0x64
	private float _legendaryChestProgress; //Field offset: 0x68
	private uint _earnedLegendaryChestCount; //Field offset: 0x6C
	private bool _showClaimLegendaryChest; //Field offset: 0x70

	public uint EarnedLegendaryChestCount
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public float LegendaryChestProgress
	{
		 get { } //Length: 6
		 set { } //Length: 134
	}

	public uint LegendaryChestShardCount
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public uint LegendaryChestShardRequirement
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public bool ShowClaimLegendaryChest
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public LegendaryLootBoxProgressVM() { }

	public uint get_EarnedLegendaryChestCount() { }

	public float get_LegendaryChestProgress() { }

	public uint get_LegendaryChestShardCount() { }

	public uint get_LegendaryChestShardRequirement() { }

	public bool get_ShowClaimLegendaryChest() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public void set_EarnedLegendaryChestCount(uint value) { }

	public void set_LegendaryChestProgress(float value) { }

	public void set_LegendaryChestShardCount(uint value) { }

	public void set_LegendaryChestShardRequirement(uint value) { }

	public void set_ShowClaimLegendaryChest(bool value) { }

}

