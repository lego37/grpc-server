namespace Uncapped;

[DateTimeDisplayConfig]
public class UncappedDateTime
{
	[SerializeField]
	private ulong _unixTimeSeconds; //Field offset: 0x10

	public DateTime Data
	{
		 get { } //Length: 300
	}

	public ulong UnixTimeSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public UncappedDateTime() { }

	public DateTime get_Data() { }

	public ulong get_UnixTimeSeconds() { }

	public void set_UnixTimeSeconds(ulong value) { }

}

