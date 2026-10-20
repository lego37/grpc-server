namespace Uncapped;

public class ProgressionRewardItemDefinition : IComparable, IComparable<ProgressionRewardItemDefinition>, IEquatable<ProgressionRewardItemDefinition>
{
	private bool _edit; //Field offset: 0x10
	[SerializeField]
	private uint _id; //Field offset: 0x14
	[SerializeField]
	private Reward _reward; //Field offset: 0x18
	[SerializeField]
	private ProgressionCriteria _criteria; //Field offset: 0x20

	public ProgressionCriteria Criteria
	{
		 get { } //Length: 5
	}

	public uint ID
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Reward Reward
	{
		 get { } //Length: 5
	}

	public ProgressionRewardItemDefinition() { }

	public override int CompareTo(object obj) { }

	public override int CompareTo(ProgressionRewardItemDefinition other) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(ProgressionRewardItemDefinition other) { }

	public ProgressionCriteria get_Criteria() { }

	public uint get_ID() { }

	public Reward get_Reward() { }

	public virtual int GetHashCode() { }

	public void set_ID(uint value) { }

	public ProgressionItemConfig ToProto() { }

}

