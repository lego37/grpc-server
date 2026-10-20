namespace Uncapped.Flatbuffers;

public enum UnitMutuallyExclusiveOutput
{
	DoNothing = 0,
	Unused_RecallAttack = 1,
	RecallRetreat = 2,
	GroupUpAtPosition = 3,
	DefendClosestBase = 4,
	DefendHighestThreatBase = 5,
	AttackClosestEnemyBase = 6,
	IdleOnSpot = 7,
	RetreatToRally = 8,
	MainEngageTargetThreshold = 9,
	NearestNonMainEngageTargetThreshold = 10,
}

