namespace Grpc.Core.Internal;

internal interface IBufferReader
{

	public Nullable<Int32> TotalLength
	{
		 get { } //Length: 0
	}

	public Nullable<Int32> get_TotalLength() { }

	public bool TryGetNextSlice(out Slice slice) { }

}

