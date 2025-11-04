namespace Uncapped;

public interface ISimulation
{

	public List<SimPlayer> Players
	{
		 get { } //Length: 0
	}

	public List<SimPlayer> get_Players() { }

	public IReadOnlyList<UInt32> GetAllianceArmyIds(uint allianceId) { }

}

