namespace Steamworks.Data;

public struct Image
{
	public uint Width; //Field offset: 0x0
	public uint Height; //Field offset: 0x4
	public Byte[] Data; //Field offset: 0x8

	public Color GetPixel(int x, int y) { }

	public virtual string ToString() { }

}

