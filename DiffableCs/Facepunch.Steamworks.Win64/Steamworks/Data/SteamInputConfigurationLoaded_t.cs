namespace Steamworks.Data;

internal struct SteamInputConfigurationLoaded_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal AppId AppID; //Field offset: 0x0
	internal ulong DeviceHandle; //Field offset: 0x4
	internal ulong MappingCreator; //Field offset: 0xC
	internal uint MajorRevision; //Field offset: 0x14
	internal uint MinorRevision; //Field offset: 0x18
	internal bool UsesSteamInputAPI; //Field offset: 0x1C
	internal bool UsesGamepadAPI; //Field offset: 0x1D

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamInputConfigurationLoaded_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

