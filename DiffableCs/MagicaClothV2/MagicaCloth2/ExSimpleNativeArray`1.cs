namespace MagicaCloth2;

[DefaultMember("Item")]
public class ExSimpleNativeArray : IDisposable
{
	private NativeArray<T> nativeArray; //Field offset: 0x0
	private int count; //Field offset: 0x0
	private int length; //Field offset: 0x0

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
		 get { } //Length: 4
	}

	public ExSimpleNativeArray`1() { }

	public ExSimpleNativeArray`1(int dataLength, bool areaOnly = false) { }

	public ExSimpleNativeArray`1(T[] dataArray) { }

	public ExSimpleNativeArray`1(NativeArray<T> array) { }

	public ExSimpleNativeArray`1(NativeList<T> array) { }

	public void Add(T data) { }

	public void AddCapacity(int capacity) { }

	public void AddRange(int dataLength, T fillData = null) { }

	public void AddRange(T[] dataArray, int cnt) { }

	public void AddRange(T[] dataArray) { }

	public void AddRange(int dataLength) { }

	public void AddRange(U[] array) { }

	public void AddRange(NativeArray<T> narray) { }

	public void AddRange(ExSimpleNativeArray<T> exarray) { }

	public void AddRange(NativeList<T> nlist) { }

	public void AddRangeStride(U[] array) { }

	public void AddRangeTypeChange(NativeArray<U> array) { }

	public void AddRangeTypeChange(U[] array) { }

	public void CopyFrom(NativeArray<T> array) { }

	public void CopyFrom(NativeArray<U> array) { }

	public void CopyFromWithTypeChangeStride(NativeArray<U> array) { }

	public void CopyTo(T[] array) { }

	public void CopyTo(U[] array) { }

	public void CopyToWithTypeChange(U[] array) { }

	public void CopyToWithTypeChangeStride(U[] array) { }

	public override void Dispose() { }

	private void Expand(int dataLength, bool force = false) { }

	public void Fill(int startIndex, int dataLength, T fillData = null) { }

	private void FillInternal(int start, int size, T fillData = null) { }

	public int get_Count() { }

	public bool get_IsValid() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public NativeArray<T> GetNativeArray() { }

	public NativeArray<U> GetNativeArray() { }

	public void set_Item(int index, T value) { }

	public void SetCount(int newCount) { }

	public T[] ToArray() { }

	public virtual string ToString() { }

}

