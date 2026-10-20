namespace Uncapped;

public class SuddenDeathRules
{
	[Range(0, 1)]
	[SerializeField]
	private float _balanceOfPowerThreshold; //Field offset: 0x10
	[Range(0, 120)]
	[SerializeField]
	private float _timeUntilDead; //Field offset: 0x14

	public float BalanceOfPowerThreshold
	{
		 get { } //Length: 6
	}

	public float TimeUntilDead
	{
		 get { } //Length: 6
	}

	public SuddenDeathRules() { }

	public float get_BalanceOfPowerThreshold() { }

	public float get_TimeUntilDead() { }

	public SuddenDeathRules ToProto() { }

}

