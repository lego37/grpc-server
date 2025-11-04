namespace Steamworks.Data;

internal struct gameserveritem_t
{
	internal servernetadr_t NetAdr; //Field offset: 0x0
	internal int Ping; //Field offset: 0x8
	internal bool HadSuccessfulResponse; //Field offset: 0xC
	internal bool DoNotRefresh; //Field offset: 0xD
	internal Byte[] GameDir; //Field offset: 0x10
	internal Byte[] Map; //Field offset: 0x18
	internal Byte[] GameDescription; //Field offset: 0x20
	internal uint AppID; //Field offset: 0x28
	internal int Players; //Field offset: 0x2C
	internal int MaxPlayers; //Field offset: 0x30
	internal int BotPlayers; //Field offset: 0x34
	internal bool Password; //Field offset: 0x38
	internal bool Secure; //Field offset: 0x39
	internal uint TimeLastPlayed; //Field offset: 0x3C
	internal int ServerVersion; //Field offset: 0x40
	internal Byte[] ServerName; //Field offset: 0x48
	internal Byte[] GameTags; //Field offset: 0x50
	internal ulong SteamID; //Field offset: 0x58

	internal string GameDescriptionUTF8() { }

	internal string GameDirUTF8() { }

	internal string GameTagsUTF8() { }

	internal static void InternalConstruct(ref gameserveritem_t self) { }

	internal static Utf8StringPointer InternalGetName(ref gameserveritem_t self) { }

	internal static void InternalSetName(ref gameserveritem_t self, string pName) { }

	internal string MapUTF8() { }

	internal string ServerNameUTF8() { }

}

