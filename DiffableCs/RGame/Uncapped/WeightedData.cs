namespace Uncapped;

public abstract class WeightedData : IWeightData
{
	[Tooltip("How likely is this prefab going to be picked?")]
	public int Weight; //Field offset: 0x10

	private override int Uncapped.IWeightData.Weight
	{
		private get { } //Length: 112
	}

	protected WeightedData() { }

	private override int Uncapped.IWeightData.get_Weight() { }

}

