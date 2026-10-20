namespace Uncapped;

public struct StatSource
{
	[SerializeField]
	private CriterionStat _stat; //Field offset: 0x0
	[SerializeField]
	private ulong _value; //Field offset: 0x8

	public CriterionStat Stat
	{
		 get { } //Length: 3
	}

	public ulong Value
	{
		 get { } //Length: 5
	}

	public StatSource(StatSource stat) { }

	public CriterionStat get_Stat() { }

	public ulong get_Value() { }

	public StatSource ToProto() { }

}

