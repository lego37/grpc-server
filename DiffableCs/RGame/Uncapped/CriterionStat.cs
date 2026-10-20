namespace Uncapped;

public struct CriterionStat : IEquatable<CriterionStat>
{
	[SerializeField]
	private CriterionStatType _statType; //Field offset: 0x0

	public CriterionStatType StatType
	{
		 get { } //Length: 3
	}

	public CriterionStat(CriterionStatType statType) { }

	public CriterionStat(CriterionStat message) { }

	public virtual bool Equals(object obj) { }

	public CriterionStatType get_StatType() { }

	public virtual int GetHashCode() { }

	private override bool System.IEquatable<Uncapped.CriterionStat>.Equals(CriterionStat other) { }

	public CriterionStat ToProto() { }

}

