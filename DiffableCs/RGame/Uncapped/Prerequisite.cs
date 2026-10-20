namespace Uncapped;

public class Prerequisite
{
	[SerializeField]
	private LabelFilter _requiredFilter; //Field offset: 0x10
	[FormerlySerializedAs("techBuilding")]
	[SerializeField]
	private TechBuilding _techBuilding; //Field offset: 0x18
	[FormerlySerializedAs("techTier")]
	[SerializeField]
	private TechTier _techTier; //Field offset: 0x1C

	public bool IsNone
	{
		 get { } //Length: 108
	}

	public LabelFilter RequiredFilter
	{
		 get { } //Length: 5
	}

	public TechBuilding TechBuilding
	{
		 get { } //Length: 4
	}

	public TechTier TechTier
	{
		 get { } //Length: 4
	}

	public Prerequisite() { }

	public void FromProto(Prerequisite prerequisite) { }

	public bool get_IsNone() { }

	public LabelFilter get_RequiredFilter() { }

	public TechBuilding get_TechBuilding() { }

	public TechTier get_TechTier() { }

	public Prerequisite ToProto() { }

}

