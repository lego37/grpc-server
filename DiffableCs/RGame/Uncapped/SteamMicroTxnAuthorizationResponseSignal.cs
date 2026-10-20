namespace Uncapped;

[IsReadOnly]
public struct SteamMicroTxnAuthorizationResponseSignal
{
	public readonly uint AppId; //Field offset: 0x0
	public readonly ulong OrderId; //Field offset: 0x8
	public readonly bool WasAuthorized; //Field offset: 0x10

	public SteamMicroTxnAuthorizationResponseSignal(uint appId, ulong orderId, bool wasAuthorized) { }

}

