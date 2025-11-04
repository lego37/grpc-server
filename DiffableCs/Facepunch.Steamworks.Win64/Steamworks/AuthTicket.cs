namespace Steamworks;

public class AuthTicket : IDisposable
{
	public Byte[] Data; //Field offset: 0x10
	public uint Handle; //Field offset: 0x18

	public AuthTicket() { }

	public void Cancel() { }

	public override void Dispose() { }

}

