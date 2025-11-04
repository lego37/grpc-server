namespace FlatBuffers;

public interface IFlatbufferObject
{

	public ByteBuffer ByteBuffer
	{
		 get { } //Length: 0
	}

	public void __init(int _i, ByteBuffer _bb) { }

	public ByteBuffer get_ByteBuffer() { }

}

