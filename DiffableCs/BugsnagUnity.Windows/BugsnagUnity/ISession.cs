namespace BugsnagUnity;

public interface ISession
{

	public IApp App
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDevice Device
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<DateTimeOffset> StartedAt
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IApp get_App() { }

	public IDevice get_Device() { }

	public string get_Id() { }

	public Nullable<DateTimeOffset> get_StartedAt() { }

	public IUser GetUser() { }

	public void set_App(IApp value) { }

	public void set_Device(IDevice value) { }

	public void set_Id(string value) { }

	public void set_StartedAt(Nullable<DateTimeOffset> value) { }

	public void SetUser(string id, string email, string name) { }

}

