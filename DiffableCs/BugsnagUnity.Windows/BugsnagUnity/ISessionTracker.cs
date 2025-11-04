namespace BugsnagUnity;

public interface ISessionTracker
{

	public Session CurrentSession
	{
		 get { } //Length: 0
	}

	public void AddException(Report report) { }

	public Session get_CurrentSession() { }

	public void PauseSession() { }

	public bool ResumeSession() { }

	public void StartManagedSession() { }

	public void StartSession() { }

}

