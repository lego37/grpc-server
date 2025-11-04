namespace Grpc.Core.Internal;

internal class AuthContextSafeHandle : SafeHandleZeroIsInvalid
{
	public struct NativeAuthProperty
	{
		public IntPtr Name; //Field offset: 0x0
		public IntPtr Value; //Field offset: 0x8
		public UIntPtr ValueLength; //Field offset: 0x10

	}

	public struct NativeAuthPropertyIterator
	{
		public IntPtr AuthContext; //Field offset: 0x0
		public UIntPtr Index; //Field offset: 0x8
		public IntPtr Name; //Field offset: 0x10

	}

	private static readonly NativeMethods Native; //Field offset: 0x0

	private static AuthContextSafeHandle() { }

	private AuthContextSafeHandle() { }

	private AuthProperty PtrToAuthProperty(IntPtr authPropertyPtr) { }

	protected virtual bool ReleaseHandle() { }

	public AuthContext ToAuthContext() { }

}

