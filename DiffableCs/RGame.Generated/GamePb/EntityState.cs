namespace GamePb;

public enum EntityState
{
	Idle = 0,
	Move = 1,
	Warmup = 2,
	Attack = 3,
	Cooldown = 4,
	Deprecated5 = 5,
	Dead = 6,
	Birth = 7,
	HoldPosition = 8,
	Activation = 9,
	TargetAssigned = 10,
	Setup = 11,
	FowReplica = 12,
	TeleportStart = 13,
	TeleportEnd = 14,
	Unintialized = -1,
}

