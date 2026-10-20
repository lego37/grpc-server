namespace Uncapped;

public class RewardItemFeatureUnlock
{
	[SerializeField]
	private FeatureUnlockBit _feature; //Field offset: 0x10

	public FeatureUnlockBit Feature
	{
		 get { } //Length: 112
	}

	public RewardItemFeatureUnlock() { }

	public void FromProto(RewardItemFeatureUnlock message) { }

	public FeatureUnlockBit get_Feature() { }

	public RewardItemFeatureUnlock ToProto() { }

}

