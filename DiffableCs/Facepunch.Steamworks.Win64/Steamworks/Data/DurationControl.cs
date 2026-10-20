namespace Steamworks.Data;

public struct DurationControl
{
	internal DurationControl_t _inner; //Field offset: 0x0

	public AppId Appid
	{
		 get { } //Length: 4
	}

	public bool Applicable
	{
		 get { } //Length: 5
	}

	internal TimeSpan PlaytimeInLastFiveHours
	{
		internal get { } //Length: 159
	}

	internal TimeSpan PlaytimeToday
	{
		internal get { } //Length: 159
	}

	internal DurationControlProgress Progress
	{
		internal get { } //Length: 112
	}

	public AppId get_Appid() { }

	public bool get_Applicable() { }

	internal TimeSpan get_PlaytimeInLastFiveHours() { }

	internal TimeSpan get_PlaytimeToday() { }

	internal DurationControlProgress get_Progress() { }

}

