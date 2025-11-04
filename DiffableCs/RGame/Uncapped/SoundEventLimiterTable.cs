namespace Uncapped;

[CreateAssetMenu(fileName = "SoundEventLimiterTable", menuName = "Scriptable Objects/Tables/SoundEventLimiterTable", order = 1)]
public class SoundEventLimiterTable : IntTable<SoundEventLimiterElement, SoundEventLimiterTable>
{
	public string Comment; //Field offset: 0x28

	public SoundEventLimiterTable() { }

}

