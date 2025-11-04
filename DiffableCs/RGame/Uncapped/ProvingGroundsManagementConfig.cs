namespace Uncapped;

public class ProvingGroundsManagementConfig
{
	[SerializeField]
	private ABTestingGroupProvingGrounds _abTestingGroups; //Field offset: 0x10

	public ABTestingGroupProvingGrounds ABTestingGroups
	{
		 get { } //Length: 5
	}

	public ProvingGroundsManagementConfig() { }

	public ABTestingGroupProvingGrounds get_ABTestingGroups() { }

	public ProvingGroundsManagementConfig ToProto() { }

}

