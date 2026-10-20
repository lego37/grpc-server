namespace FlatBuffers;

public class FlatBufferBuilder
{
	private int _space; //Field offset: 0x10
	private ByteBuffer _bb; //Field offset: 0x18
	private int _minAlign; //Field offset: 0x20
	private Int32[] _vtable; //Field offset: 0x28
	private int _vtableSize; //Field offset: 0x30
	private int _objectStart; //Field offset: 0x34
	private Int32[] _vtables; //Field offset: 0x38
	private int _numVtables; //Field offset: 0x40
	private int _vectorNumElems; //Field offset: 0x44
	private Dictionary<String, StringOffset> _sharedStringMap; //Field offset: 0x48
	[CompilerGenerated]
	private bool <ForceDefaults>k__BackingField; //Field offset: 0x50

	public ByteBuffer DataBuffer
	{
		 get { } //Length: 5
	}

	public bool ForceDefaults
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Offset
	{
		 get { } //Length: 38
	}

	public FlatBufferBuilder(int initialSize) { }

	public FlatBufferBuilder(ByteBuffer buffer) { }

	public void Add(Span<T> x) { }

	public void Add(IntPtr ptr, int sizeInBytes) { }

	public void Add(ArraySegment<T> x) { }

	public void Add(T[] x) { }

	public void AddBool(bool x) { }

	public void AddBool(int o, Nullable<Boolean> x) { }

	public void AddBool(int o, bool x, bool d) { }

	public void AddByte(byte x) { }

	public void AddByte(int o, byte x, byte d) { }

	public void AddByte(int o, Nullable<Byte> x) { }

	public void AddDouble(int o, Nullable<Double> x) { }

	public void AddDouble(int o, double x, double d) { }

	public void AddDouble(double x) { }

	public void AddFloat(int o, Nullable<Single> x) { }

	public void AddFloat(int o, float x, double d) { }

	public void AddFloat(float x) { }

	public void AddInt(int o, int x, int d) { }

	public void AddInt(int o, Nullable<Int32> x) { }

	public void AddInt(int x) { }

	public void AddLong(int o, long x, long d) { }

	public void AddLong(int o, Nullable<Int64> x) { }

	public void AddLong(long x) { }

	public void AddOffset(int off) { }

	public void AddOffset(int o, int x, int d) { }

	public void AddSbyte(int o, Nullable<SByte> x) { }

	public void AddSbyte(sbyte x) { }

	public void AddSbyte(int o, sbyte x, sbyte d) { }

	public void AddShort(int o, short x, int d) { }

	public void AddShort(int o, Nullable<Int16> x) { }

	public void AddShort(short x) { }

	public void AddStruct(int voffset, int x, int d) { }

	public void AddUint(int o, Nullable<UInt32> x) { }

	public void AddUint(int o, uint x, uint d) { }

	public void AddUint(uint x) { }

	public void AddUlong(ulong x) { }

	public void AddUlong(int o, Nullable<UInt64> x) { }

	public void AddUlong(int o, ulong x, ulong d) { }

	public void AddUshort(int o, Nullable<UInt16> x) { }

	public void AddUshort(int o, ushort x, ushort d) { }

	public void AddUshort(ushort x) { }

	public void Clear() { }

	public StringOffset CreateSharedString(string s) { }

	public StringOffset CreateString(string s) { }

	public StringOffset CreateUTF8String(Span<Byte> chars) { }

	public VectorOffset CreateVectorOfTables(Offset<T>[] offsets) { }

	public int EndTable() { }

	public VectorOffset EndVector() { }

	public void Finish(int rootTable, string fileIdentifier) { }

	protected void Finish(int rootTable, string fileIdentifier, bool sizePrefix) { }

	public void Finish(int rootTable) { }

	protected void Finish(int rootTable, bool sizePrefix) { }

	public void FinishSizePrefixed(int rootTable, string fileIdentifier) { }

	public void FinishSizePrefixed(int rootTable) { }

	public ByteBuffer get_DataBuffer() { }

	[CompilerGenerated]
	public bool get_ForceDefaults() { }

	public int get_Offset() { }

	private void GrowBuffer() { }

	public void Nested(int obj) { }

	public void NotNested() { }

	public void Pad(int size) { }

	public void Prep(int size, int additionalBytes) { }

	public void Put(T[] x) { }

	public void Put(IntPtr ptr, int sizeInBytes) { }

	public void Put(Span<T> x) { }

	public void Put(ArraySegment<T> x) { }

	public void PutBool(bool x) { }

	public void PutByte(byte x) { }

	public void PutDouble(double x) { }

	public void PutFloat(float x) { }

	public void PutInt(int x) { }

	public void PutLong(long x) { }

	public void PutSbyte(sbyte x) { }

	public void PutShort(short x) { }

	public void PutUint(uint x) { }

	public void PutUlong(ulong x) { }

	public void PutUshort(ushort x) { }

	public void Required(int table, int field) { }

	[CompilerGenerated]
	public void set_ForceDefaults(bool value) { }

	public Byte[] SizedByteArray() { }

	public void Slot(int voffset) { }

	public void StartTable(int numfields) { }

	public void StartVector(int elemSize, int count, int alignment) { }

}

