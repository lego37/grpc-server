namespace Uncapped;

public class ProgressionCriteria
{
	[HideInInspector]
	[SerializeField]
	private ProgressionOperator _operator; //Field offset: 0x10
	[SerializeField]
	private Criterion[] _criteria; //Field offset: 0x18

	public Criterion[] Criteria
	{
		 get { } //Length: 5
	}

	public ProgressionOperator Operator
	{
		 get { } //Length: 112
	}

	public ProgressionCriteria() { }

	public bool CriteriaMet(StatSourceCollection statSource) { }

	public void FromProto(ProgressionCriteria message) { }

	public Criterion[] get_Criteria() { }

	public ProgressionOperator get_Operator() { }

	public ProgressionCriteria ToProto() { }

}

