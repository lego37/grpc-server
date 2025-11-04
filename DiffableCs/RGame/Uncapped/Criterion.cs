namespace Uncapped;

public class Criterion
{
	[SerializeField]
	private CriterionStat _stat; //Field offset: 0x10
	[HideInInspector]
	[SerializeField]
	private CriterionOperator _operator; //Field offset: 0x14
	[SerializeField]
	private ulong _value; //Field offset: 0x18

	private CriterionOperator Operator
	{
		private get { } //Length: 4
	}

	public CriterionStat Stat
	{
		 get { } //Length: 112
	}

	public ulong Value
	{
		 get { } //Length: 5
	}

	public Criterion() { }

	public bool CriterionMet(ulong value) { }

	public void FromProto(Criterion message) { }

	private CriterionOperator get_Operator() { }

	public CriterionStat get_Stat() { }

	public ulong get_Value() { }

	public Criterion ToProto() { }

}

