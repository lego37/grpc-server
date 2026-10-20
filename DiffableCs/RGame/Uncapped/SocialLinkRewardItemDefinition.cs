namespace Uncapped;

public class SocialLinkRewardItemDefinition : IComparable, IComparable<SocialLinkRewardItemDefinition>, IEquatable<SocialLinkRewardItemDefinition>
{
	private bool _edit; //Field offset: 0x10
	[SerializeField]
	public uint Id; //Field offset: 0x14
	[SerializeField]
	public Reward Reward; //Field offset: 0x18

	public SocialLinkRewardItemDefinition() { }

	public override int CompareTo(object obj) { }

	public override int CompareTo(SocialLinkRewardItemDefinition other) { }

	public override bool Equals(SocialLinkRewardItemDefinition other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public SocialLinkRewardItemConfig ToProto() { }

}

