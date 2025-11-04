namespace Uncapped;

[CreateAssetMenu(fileName = "AbilityGroup", menuName = "Scriptable Objects/Abilities/Upgrade Tech Building")]
public class UpgradeTechBuildingAbilityDefinition : AbilityDefinition
{
	[FormerlySerializedAs("building")]
	[SerializeField]
	private TechBuilding _building; //Field offset: 0x48
	[SerializeField]
	private TechTier _tier; //Field offset: 0x4C
	[FormerlySerializedAs("researchTime")]
	[Range(0, 120)]
	[SerializeField]
	[Tooltip("How long in seconds does researching the next tech tier take to complete")]
	private float _researchTime; //Field offset: 0x50

	public TechBuilding Building
	{
		 get { } //Length: 4
	}

	public float ResearchTime
	{
		 get { } //Length: 6
	}

	public TechTier Tier
	{
		 get { } //Length: 4
	}

	public UpgradeTechBuildingAbilityDefinition() { }

	public TechBuilding get_Building() { }

	public float get_ResearchTime() { }

	public TechTier get_Tier() { }

	public virtual AbilityConfig ToProto() { }

}

