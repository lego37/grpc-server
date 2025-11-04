namespace Uncapped;

[CreateAssetMenu(fileName = "GpuScoreTable", menuName = "Scriptable Objects/GpuScoreTable", order = 100)]
public class GpuScoreTable : ScriptableObject
{
	public GpuScore[] TableContent; //Field offset: 0x18

	public GpuScoreTable() { }

}

