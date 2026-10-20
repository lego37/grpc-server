namespace CommonPb;

public enum Error
{
	Ok = 0,
	Timeout = 1,
	GeneralFailure = 2,
	Backoff = 3,
	UnderMaintenance = 4,
	ServiceDraining = 5,
	DataLocked = 6,
	ConnectionIdle = 7,
	DuplicateLogin = 8,
}

