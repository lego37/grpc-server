namespace Uncapped;

public class DailyLoginRewardTrackItem : IntegerElement<DailyLoginRewardTrackItem, DailyLoginRewardTrackTable>
{
	[SerializeField]
	private DailyLoginRewardTrackDefinition _definition; //Field offset: 0x18

	public DailyLoginRewardTrackDefinition Definition
	{
		 get { } //Length: 5
	}

	private string Name
	{
		private get { } //Length: 20
	}

	public DailyLoginRewardTrackItem() { }

	public DailyLoginRewardTrackDefinition get_Definition() { }

	private string get_Name() { }

	public virtual string GetName() { }

}

