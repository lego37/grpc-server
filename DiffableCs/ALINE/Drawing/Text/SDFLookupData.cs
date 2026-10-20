namespace Drawing.Text;

internal struct SDFLookupData
{
	public const ushort Newline = 65535; //Field offset: 0x0
	public NativeArray<SDFCharacter> characters; //Field offset: 0x0
	private Dictionary<Char, Int32> lookup; //Field offset: 0x10
	public Material material; //Field offset: 0x18

	public SDFLookupData(SDFFont font) { }

	public void Dispose() { }

	public int GetIndex(char c) { }

}

