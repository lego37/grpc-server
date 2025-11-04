namespace Steamworks.Data;

internal struct TimedTrialStatus_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal AppId AppID; //Field offset: 0x0
	internal bool IsOffline; //Field offset: 0x4
	internal uint SecondsAllowed; //Field offset: 0x8
	internal uint SecondsPlayed; //Field offset: 0xC

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static TimedTrialStatus_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

