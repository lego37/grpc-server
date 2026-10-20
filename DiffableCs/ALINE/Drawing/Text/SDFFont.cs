namespace Drawing.Text;

internal struct SDFFont
{
	public string name; //Field offset: 0x0
	public int size; //Field offset: 0x8
	public int width; //Field offset: 0xC
	public int height; //Field offset: 0x10
	public bool bold; //Field offset: 0x14
	public bool italic; //Field offset: 0x15
	public SDFCharacter[] characters; //Field offset: 0x18
	public Material material; //Field offset: 0x20

}

