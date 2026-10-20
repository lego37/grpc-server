namespace Uncapped;

[Extension]
public static class SimTechInfoExtensions
{
	public const TechTier MaxTechTier = 2; //Field offset: 0x0

	[Extension]
	public static TechTier AsFlatbufferEnum(TechTier techTier) { }

	[Extension]
	public static TechTier GetBuildingTechTier(TechInfo techInfo, TechBuilding techBuilding) { }

	[Extension]
	public static TechTier GetMaxResearchableTechTier(TechBuilding techBuilding, StaticGameData staticGameData, SimDeck simDeck) { }

	[Extension]
	public static float GetMaxResearchProgress(TechInfo techInfo) { }

	[Extension]
	public static float GetResearchProgress(TechInfo techInfo, TechBuilding techBuilding) { }

	[Extension]
	public static float GetTechResearchRemainingPercentage(TechInfo techInfo, TechBuilding techbuilding) { }

	[Extension]
	public static bool IsAnyResearchInProgress(TechInfo techInfo) { }

	[Extension]
	public static bool IsFullyCompleted(TechInfo techInfo, TechBuilding techBuilding, StaticGameData staticGameData, SimDeck simDeck) { }

	[Extension]
	public static bool IsRelevantResearchingInProgress(TechInfo techInfo, TechBuilding techBuilding, TechTier techtier) { }

	[Extension]
	public static bool IsResearchFullyComplete(TechInfo techInfo, TechBuilding techBuilding) { }

	[Extension]
	public static bool IsResearchInProgress(TechInfo techInfo, TechBuilding techBuilding) { }

	[Extension]
	public static bool MeetsPrerequisite(TechInfo techInfo, Prerequisite prerequisite) { }

}

