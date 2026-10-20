namespace Uncapped;

public class BattlePassDefinition
{
	[SerializeField]
	private IntKey<ProgressionItem> _freeBattlePass; //Field offset: 0x10
	[SerializeField]
	private IntKey<ProgressionItem> _paidBattlePass; //Field offset: 0x14
	[SerializeField]
	private IntKey<Entitlement> _paidBattlePassEntitlement; //Field offset: 0x18

	public IntKey<ProgressionItem> FreeBattlePass
	{
		 get { } //Length: 112
	}

	public IntKey<ProgressionItem> PaidBattlePass
	{
		 get { } //Length: 4
	}

	public IntKey<Entitlement> PaidBattlePassEntitlement
	{
		 get { } //Length: 4
	}

	public BattlePassDefinition() { }

	public IntKey<ProgressionItem> get_FreeBattlePass() { }

	public IntKey<ProgressionItem> get_PaidBattlePass() { }

	public IntKey<Entitlement> get_PaidBattlePassEntitlement() { }

	public BattlePassConfig ToProto() { }

}

