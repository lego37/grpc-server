namespace Uncapped;

public class ArmySetup : IComparable<ArmySetup>
{
	private const string ArmyPositionHorizontalGroup = "ArmyPosition"; //Field offset: 0x0
	public ArmySetupId ArmyId; //Field offset: 0x10
	public AllianceSetupId AllianceId; //Field offset: 0x14
	[Tooltip("ArmyPosition for this ArmyId if the local alliance is one of the Flipped Perspective Alliances")]
	public ArmySetupId FlippedArmyPosition; //Field offset: 0x18

	[Tooltip("ArmyPosition for this ArmyId if the local alliance is not one of the Flipped Perspective Alliances")]
	public ArmySetupId DefaultArmyPosition
	{
		 get { } //Length: 112
	}

	public ArmySetup(ArmySetupId armyId) { }

	public override int CompareTo(ArmySetup compareTo) { }

	public ArmySetupId get_DefaultArmyPosition() { }

}

