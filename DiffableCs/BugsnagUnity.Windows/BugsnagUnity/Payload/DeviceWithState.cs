namespace BugsnagUnity.Payload;

[Nullable(0)]
[NullableContext(1)]
public class DeviceWithState : Device, IDeviceWithState, IDevice
{
	private const string FREE_DISK_KEY = "freeDisk"; //Field offset: 0x0
	private const string FREE_MEMORY_KEY = "freeMemory"; //Field offset: 0x0
	private const string ORIENTATION_KEY = "orientation"; //Field offset: 0x0
	private const string TIME_KEY = "time"; //Field offset: 0x0

	public override Nullable<Int64> FreeDisk
	{
		 get { } //Length: 247
		 set { } //Length: 176
	}

	public override Nullable<Int64> FreeMemory
	{
		 get { } //Length: 247
		 set { } //Length: 176
	}

	[Nullable(2)]
	public override string Orientation
	{
		[NullableContext(2)]
		 get { } //Length: 117
		[NullableContext(2)]
		 set { } //Length: 131
	}

	public override Nullable<DateTimeOffset> Time
	{
		 get { } //Length: 257
		 set { } //Length: 187
	}

	internal DeviceWithState(Dictionary<String, Object> cachedData) { }

	internal DeviceWithState(Configuration configuration, string deviceId) { }

	public override Nullable<Int64> get_FreeDisk() { }

	public override Nullable<Int64> get_FreeMemory() { }

	[NullableContext(2)]
	public override string get_Orientation() { }

	public override Nullable<DateTimeOffset> get_Time() { }

	public override void set_FreeDisk(Nullable<Int64> value) { }

	public override void set_FreeMemory(Nullable<Int64> value) { }

	[NullableContext(2)]
	public override void set_Orientation(string value) { }

	public override void set_Time(Nullable<DateTimeOffset> value) { }

}

