namespace Steamworks.Data;

internal struct DurationControl_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal AppId Appid; //Field offset: 0x4
	internal bool Applicable; //Field offset: 0x8
	internal int CsecsLast5h; //Field offset: 0xC
	internal DurationControlProgress Progress; //Field offset: 0x10
	internal DurationControlNotification Otification; //Field offset: 0x14
	internal int CsecsToday; //Field offset: 0x18
	internal int CsecsRemaining; //Field offset: 0x1C

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static DurationControl_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

