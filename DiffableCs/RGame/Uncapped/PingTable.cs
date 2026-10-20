namespace Uncapped;

[CreateAssetMenu(fileName = "PingTable", menuName = "Scriptable Objects/Tables/PingTable", order = 1)]
public class PingTable : IntTable<PingType, PingTable>
{

	public PingTable() { }

	public IntKey<PingType> GetPingType(AbilityGroup abilityGroup) { }

}

