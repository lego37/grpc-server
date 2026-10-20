namespace BugsnagUnity.Payload;

public interface IThread
{

	public Nullable<Boolean> ErrorReportingThread
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public List<IStackframe> Stacktrace
	{
		 get { } //Length: 0
	}

	public string Type
	{
		 get { } //Length: 0
	}

	public Nullable<Boolean> get_ErrorReportingThread() { }

	public string get_Id() { }

	public string get_Name() { }

	public List<IStackframe> get_Stacktrace() { }

	public string get_Type() { }

	public void set_Id(string value) { }

	public void set_Name(string value) { }

}

