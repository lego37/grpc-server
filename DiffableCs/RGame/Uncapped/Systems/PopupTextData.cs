namespace Uncapped.Systems;

public class PopupTextData
{
	private const int BufferSize = 2000; //Field offset: 0x0
	public NativeArray<FixedString32Bytes> Text; //Field offset: 0x10
	public NativeArray<Vector3> StartPos; //Field offset: 0x20
	public NativeArray<Color> Color; //Field offset: 0x30
	public NativeArray<Single> ExpireTime; //Field offset: 0x40
	public int BufferIndex; //Field offset: 0x50
	public int LastFinishedIndex; //Field offset: 0x54

	public PopupTextData() { }

	public void Dispose() { }

	public void Init() { }

}

