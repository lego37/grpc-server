namespace Steamworks.Data;

public struct DownloadProgress
{
	public bool Active; //Field offset: 0x0
	public ulong BytesDownloaded; //Field offset: 0x8
	public ulong BytesTotal; //Field offset: 0x10

	public ulong BytesRemaining
	{
		 get { } //Length: 9
	}

	public ulong get_BytesRemaining() { }

}

