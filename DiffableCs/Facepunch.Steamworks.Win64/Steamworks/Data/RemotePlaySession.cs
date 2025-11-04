namespace Steamworks.Data;

public struct RemotePlaySession
{
	[CompilerGenerated]
	private uint <Id>k__BackingField; //Field offset: 0x0

	public string ClientName
	{
		 get { } //Length: 168
	}

	public SteamDeviceFormFactor FormFactor
	{
		 get { } //Length: 159
	}

	public uint Id
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public bool IsValid
	{
		 get { } //Length: 7
	}

	public SteamId SteamId
	{
		 get { } //Length: 159
	}

	public string get_ClientName() { }

	public SteamDeviceFormFactor get_FormFactor() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Id() { }

	public bool get_IsValid() { }

	public SteamId get_SteamId() { }

	public static RemotePlaySession op_Implicit(uint value) { }

	public static uint op_Implicit(RemotePlaySession value) { }

	[CompilerGenerated]
	public void set_Id(uint value) { }

	public virtual string ToString() { }

}

