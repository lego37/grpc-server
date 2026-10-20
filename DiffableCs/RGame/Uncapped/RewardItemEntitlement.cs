namespace Uncapped;

public class RewardItemEntitlement
{
	[SerializeField]
	private IntKey<Entitlement> _id; //Field offset: 0x10

	public IntKey<Entitlement> Id
	{
		 get { } //Length: 112
	}

	public RewardItemEntitlement() { }

	public void FromProto(RewardItemEntitlement message) { }

	public IntKey<Entitlement> get_Id() { }

	public RewardItemEntitlement ToProto() { }

}

