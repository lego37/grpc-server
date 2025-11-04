namespace Grpc.Core.Internal;

internal class CallCredentialsSafeHandle : SafeHandleZeroIsInvalid
{
	private static readonly NativeMethods Native; //Field offset: 0x0

	private static CallCredentialsSafeHandle() { }

	private CallCredentialsSafeHandle() { }

	public static CallCredentialsSafeHandle CreateComposite(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

	protected virtual bool ReleaseHandle() { }

}

