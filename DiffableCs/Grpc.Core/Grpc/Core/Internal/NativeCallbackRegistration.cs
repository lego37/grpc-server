namespace Grpc.Core.Internal;

internal class NativeCallbackRegistration : IDisposable
{
	private readonly GCHandle handle; //Field offset: 0x10

	public IntPtr Tag
	{
		 get { } //Length: 5
	}

	public NativeCallbackRegistration(GCHandle handle) { }

	public override void Dispose() { }

	public IntPtr get_Tag() { }

}

