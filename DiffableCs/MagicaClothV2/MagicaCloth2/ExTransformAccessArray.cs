namespace MagicaCloth2;

[DefaultMember("Item")]
public class ExTransformAccessArray : IDisposable
{
	private TransformAccessArray transformArray; //Field offset: 0x10
	private int nativeLength; //Field offset: 0x18
	private Queue<Int32> emptyStack; //Field offset: 0x20
	private Dictionary<Int32, Int32> useIndexDict; //Field offset: 0x28
	private Dictionary<Int32, Int32> indexDict; //Field offset: 0x30
	private Dictionary<Int32, Int32> referenceDict; //Field offset: 0x38

	public int Count
	{
		 get { } //Length: 68
	}

	public Transform Item
	{
		 get { } //Length: 92
	}

	public int Length
	{
		 get { } //Length: 4
	}

	public ExTransformAccessArray(int capacity, int desiredJobCount = -1) { }

	public int Add(Transform element) { }

	public void Clear() { }

	public override void Dispose() { }

	public bool Exist(int index) { }

	public bool Exist(Transform element) { }

	public int get_Count() { }

	public Transform get_Item(int index) { }

	public int get_Length() { }

	public int GetIndex(Transform element) { }

	public TransformAccessArray GetTransformAccessArray() { }

	public void Remove(int index) { }

}

