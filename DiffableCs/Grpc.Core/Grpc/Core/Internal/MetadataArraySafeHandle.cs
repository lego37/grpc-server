namespace Grpc.Core.Internal;

internal class MetadataArraySafeHandle : SafeHandleZeroIsInvalid
{
	private static readonly NativeMethods Native; //Field offset: 0x0

	internal IntPtr Handle
	{
		internal get { } //Length: 5
	}

	private static MetadataArraySafeHandle() { }

	private MetadataArraySafeHandle() { }

	public static MetadataArraySafeHandle Create(Metadata metadata) { }

	internal IntPtr get_Handle() { }

	public static Metadata ReadMetadataFromPtrUnsafe(IntPtr metadataArray) { }

	protected virtual bool ReleaseHandle() { }

}

