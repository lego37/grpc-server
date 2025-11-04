namespace MagicaCloth2;

[DefaultMember("Item")]
public class ExNativeArray : IDisposable
{
	private NativeArray<T> nativeArray; //Field offset: 0x0
	private List<DataChunk> emptyChunks; //Field offset: 0x0
	private int useCount; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public bool IsValid
	{
		 get { } //Length: 9
	}

	public T Item
	{
		 get { } //Length: 33
		 set { } //Length: 32
	}

	public int Length
	{
		 get { } //Length: 14
	}

	public ExNativeArray`1() { }

	public ExNativeArray`1(int emptyLength, bool create = false) { }

	public ExNativeArray`1(int emptyLength, T fillData) { }

	public ExNativeArray`1(NativeArray<T> dataArray) { }

	public ExNativeArray`1(T[] dataArray) { }

	public DataChunk Add(T data) { }

	public void AddEmpty(int dataLength) { }

	private void AddEmptyChunk(DataChunk chunk) { }

	public DataChunk AddRange(NativeArray<U> udata) { }

	public DataChunk AddRange(U[] array) { }

	public DataChunk AddRange(ExSimpleNativeArray<T> exarray) { }

	public DataChunk AddRange(ExNativeArray<T> exarray) { }

	public DataChunk AddRange(int dataLength) { }

	public DataChunk AddRange(T[] array) { }

	public DataChunk AddRange(int dataLength, T fillData = null) { }

	public DataChunk AddRange(NativeArray<T> narray, int length = 0) { }

	public DataChunk AddRangeStride(U[] array) { }

	public DataChunk AddRangeTypeChange(U[] array) { }

	public void Clear() { }

	public void CopyFrom(NativeArray<U> array) { }

	public void CopyFrom(NativeArray<T> array) { }

	public void CopyTo(U[] array) { }

	public void CopyTo(T[] array) { }

	public void CopyTypeChange(U[] array) { }

	public void CopyTypeChangeStride(U[] array) { }

	public override void Dispose() { }

	public DataChunk Expand(DataChunk c, int newDataLength) { }

	public DataChunk ExpandAndFill(DataChunk c, int newDataLength, T fillData = null, T clearData = null) { }

	public void Fill(T fillData = null) { }

	public void Fill(DataChunk chunk, T fillData = null) { }

	private void FillInternal(int start, int size, T fillData = null) { }

	public int get_Count() { }

	public bool get_IsValid() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	private DataChunk GetEmptyChunk(int dataLength) { }

	public NativeArray<U> GetNativeArray() { }

	public NativeArray<T> GetNativeArray() { }

	public T GetRef(int index) { }

	public void Remove(DataChunk chunk) { }

	public void RemoveAndFill(DataChunk chunk, T clearData = null) { }

	public void set_Item(int index, T value) { }

	public T[] ToArray() { }

	public virtual string ToString() { }

	public string ToSummary() { }

}

