namespace BugsnagUnity.Payload;

public interface IDeviceWithState : IDevice
{

	public Nullable<Int64> FreeDisk
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Int64> FreeMemory
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Orientation
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<DateTimeOffset> Time
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Int64> get_FreeDisk() { }

	public Nullable<Int64> get_FreeMemory() { }

	public string get_Orientation() { }

	public Nullable<DateTimeOffset> get_Time() { }

	public void set_FreeDisk(Nullable<Int64> value) { }

	public void set_FreeMemory(Nullable<Int64> value) { }

	public void set_Orientation(string value) { }

	public void set_Time(Nullable<DateTimeOffset> value) { }

}

