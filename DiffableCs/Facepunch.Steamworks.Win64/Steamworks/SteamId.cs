namespace Steamworks;

public struct SteamId
{
	public ulong Value; //Field offset: 0x0

	public uint AccountId
	{
		 get { } //Length: 3
	}

	public bool IsValid
	{
		 get { } //Length: 8
	}

	public uint get_AccountId() { }

	public bool get_IsValid() { }

	public static SteamId op_Implicit(ulong value) { }

	public static ulong op_Implicit(SteamId value) { }

	public virtual string ToString() { }

}

