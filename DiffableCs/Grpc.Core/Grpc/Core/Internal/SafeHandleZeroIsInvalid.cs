namespace Grpc.Core.Internal;

internal abstract class SafeHandleZeroIsInvalid : SafeHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 9
	}

	public SafeHandleZeroIsInvalid() { }

	public virtual bool get_IsInvalid() { }

}

