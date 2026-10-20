namespace Steamworks.Data;

internal struct NetMsg
{
	internal IntPtr DataPtr; //Field offset: 0x0
	internal int DataSize; //Field offset: 0x8
	internal Connection Connection; //Field offset: 0xC
	internal NetIdentity Identity; //Field offset: 0x10
	internal long ConnectionUserData; //Field offset: 0x98
	internal long RecvTime; //Field offset: 0xA0
	internal long MessageNumber; //Field offset: 0xA8
	internal IntPtr FreeDataPtr; //Field offset: 0xB0
	internal IntPtr ReleasePtr; //Field offset: 0xB8
	internal int Channel; //Field offset: 0xC0
	internal SendType Flags; //Field offset: 0xC4
	internal long UserData; //Field offset: 0xC8
	internal ushort IdxLane; //Field offset: 0xD0
	internal ushort _pad1__; //Field offset: 0xD2

	internal static void InternalRelease(NetMsg* self) { }

}

