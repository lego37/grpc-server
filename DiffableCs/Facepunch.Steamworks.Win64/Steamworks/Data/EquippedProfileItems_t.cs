namespace Steamworks.Data;

internal struct EquippedProfileItems_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong SteamID; //Field offset: 0x4
	internal bool HasAnimatedAvatar; //Field offset: 0xC
	internal bool HasAvatarFrame; //Field offset: 0xD
	internal bool HasProfileModifier; //Field offset: 0xE
	internal bool HasProfileBackground; //Field offset: 0xF
	internal bool HasMiniProfileBackground; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static EquippedProfileItems_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

