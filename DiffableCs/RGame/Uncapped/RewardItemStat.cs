namespace Uncapped;

public class RewardItemStat
{
	[SerializeField]
	private StatSource _statSource; //Field offset: 0x10

	public StatSource StatSource
	{
		 get { } //Length: 11
	}

	public RewardItemStat() { }

	public void FromProto(RewardItemStat message) { }

	public StatSource get_StatSource() { }

	public RewardItemStat ToProto() { }

}

