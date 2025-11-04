namespace Steamworks.Data;

internal struct P2PSessionState_t
{
	internal byte ConnectionActive; //Field offset: 0x0
	internal byte Connecting; //Field offset: 0x1
	internal byte P2PSessionError; //Field offset: 0x2
	internal byte UsingRelay; //Field offset: 0x3
	internal int BytesQueuedForSend; //Field offset: 0x4
	internal int PacketsQueuedForSend; //Field offset: 0x8
	internal uint RemoteIP; //Field offset: 0xC
	internal ushort RemotePort; //Field offset: 0x10

}

