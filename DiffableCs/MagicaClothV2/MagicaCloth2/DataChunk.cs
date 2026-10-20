namespace MagicaCloth2;

public struct DataChunk
{
	public int startIndex; //Field offset: 0x0
	public int dataLength; //Field offset: 0x4

	public static DataChunk Empty
	{
		 get { } //Length: 3
	}

	public bool IsValid
	{
		 get { } //Length: 8
	}

	public DataChunk(int sindex, int length) { }

	public DataChunk(int sindex) { }

	public void Clear() { }

	public static DataChunk get_Empty() { }

	public bool get_IsValid() { }

	public virtual string ToString() { }

}

