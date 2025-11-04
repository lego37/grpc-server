namespace Uncapped;

public class DailyLoginRewardItemDefinition : IComparable, IComparable<DailyLoginRewardItemDefinition>, IEquatable<DailyLoginRewardItemDefinition>
{
	private bool _edit; //Field offset: 0x10
	[SerializeField]
	private uint _id; //Field offset: 0x14
	[SerializeField]
	private Reward _reward; //Field offset: 0x18

	public uint ID
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Reward Reward
	{
		 get { } //Length: 5
	}

	public DailyLoginRewardItemDefinition() { }

	public override int CompareTo(object obj) { }

	public override int CompareTo(DailyLoginRewardItemDefinition other) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(DailyLoginRewardItemDefinition other) { }

	public uint get_ID() { }

	public Reward get_Reward() { }

	public virtual int GetHashCode() { }

	public void set_ID(uint value) { }

	public DailyLoginRewardItemConfig ToProto() { }

}

