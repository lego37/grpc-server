namespace Uncapped;

[CreateAssetMenu(fileName = "LargeGroupAudioTable", menuName = "Scriptable Objects/Tables/LargeGroupAudioTable", order = 1)]
public class LargeGroupAudioTable : IntTable<LargeGroupAudioElement, LargeGroupAudioTable>
{
	public string Comment; //Field offset: 0x28

	public LargeGroupAudioTable() { }

}

