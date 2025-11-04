namespace MagicaCloth2;

public class MultiDataBuilder : IDisposable
{
	private int indexCount; //Field offset: 0x0
	public NativeParallelMultiHashMap<Int32, T> Map; //Field offset: 0x0

	public MultiDataBuilder`1(int indexCount, int dataCapacity) { }

	public void Add(int key, T data) { }

	public int Count() { }

	public int CountValuesForKey(int key) { }

	public override void Dispose() { }

	public int GetDataCount(int index) { }

	public ValueTuple<T[], UInt32[]> ToArray() { }

	public UInt32[] ToIndexArray() { }

	public void ToNativeArray(out NativeArray<UInt32>& indexArray, out NativeArray<T>& dataArray) { }

}

