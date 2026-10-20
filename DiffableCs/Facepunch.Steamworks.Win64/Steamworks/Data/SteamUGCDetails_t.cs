namespace Steamworks.Data;

internal struct SteamUGCDetails_t
{
	internal PublishedFileId PublishedFileId; //Field offset: 0x0
	internal Result Result; //Field offset: 0x8
	internal WorkshopFileType FileType; //Field offset: 0xC
	internal AppId CreatorAppID; //Field offset: 0x10
	internal AppId ConsumerAppID; //Field offset: 0x14
	internal Byte[] Title; //Field offset: 0x18
	internal Byte[] Description; //Field offset: 0x20
	internal ulong SteamIDOwner; //Field offset: 0x28
	internal uint TimeCreated; //Field offset: 0x30
	internal uint TimeUpdated; //Field offset: 0x34
	internal uint TimeAddedToUserList; //Field offset: 0x38
	internal RemoteStoragePublishedFileVisibility Visibility; //Field offset: 0x3C
	internal bool Banned; //Field offset: 0x40
	internal bool AcceptedForUse; //Field offset: 0x41
	internal bool TagsTruncated; //Field offset: 0x42
	internal Byte[] Tags; //Field offset: 0x48
	internal ulong File; //Field offset: 0x50
	internal ulong PreviewFile; //Field offset: 0x58
	internal Byte[] PchFileName; //Field offset: 0x60
	internal int FileSize; //Field offset: 0x68
	internal int PreviewFileSize; //Field offset: 0x6C
	internal Byte[] URL; //Field offset: 0x70
	internal uint VotesUp; //Field offset: 0x78
	internal uint VotesDown; //Field offset: 0x7C
	internal float Score; //Field offset: 0x80
	internal uint NumChildren; //Field offset: 0x84

	internal string DescriptionUTF8() { }

	internal string PchFileNameUTF8() { }

	internal string TagsUTF8() { }

	internal string TitleUTF8() { }

	internal string URLUTF8() { }

}

