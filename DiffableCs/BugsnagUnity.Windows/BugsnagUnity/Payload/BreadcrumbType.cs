namespace BugsnagUnity.Payload;

[Flags]
public enum BreadcrumbType
{
	Navigation = 0,
	Request = 1,
	Process = 2,
	Log = 3,
	User = 4,
	State = 5,
	Error = 6,
	Manual = 7,
}

