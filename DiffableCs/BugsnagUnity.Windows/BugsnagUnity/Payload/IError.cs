namespace BugsnagUnity.Payload;

public interface IError
{

	public string ErrorClass
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string ErrorMessage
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

	public string get_ErrorClass() { }

	public string get_ErrorMessage() { }

	public List<IStackframe> get_Stacktrace() { }

	public string get_Type() { }

	public void set_ErrorClass(string value) { }

	public void set_ErrorMessage(string value) { }

}

