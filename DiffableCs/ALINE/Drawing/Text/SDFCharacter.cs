namespace Drawing.Text;

internal struct SDFCharacter
{
	public char codePoint; //Field offset: 0x0
	private float2 uvtopleft; //Field offset: 0x4
	private float2 uvbottomright; //Field offset: 0xC
	private float2 vtopleft; //Field offset: 0x14
	private float2 vbottomright; //Field offset: 0x1C
	public float advance; //Field offset: 0x24

	public float2 uvBottomLeft
	{
		 get { } //Length: 19
	}

	public float2 uvBottomRight
	{
		 get { } //Length: 19
	}

	public float2 uvTopLeft
	{
		 get { } //Length: 19
	}

	public float2 uvTopRight
	{
		 get { } //Length: 19
	}

	public float2 vertexBottomLeft
	{
		 get { } //Length: 19
	}

	public float2 vertexBottomRight
	{
		 get { } //Length: 19
	}

	public float2 vertexTopLeft
	{
		 get { } //Length: 19
	}

	public float2 vertexTopRight
	{
		 get { } //Length: 19
	}

	public SDFCharacter(char codePoint, int x, int y, int width, int height, int originX, int originY, int advance, int textureWidth, int textureHeight, float defaultSize) { }

	public float2 get_uvBottomLeft() { }

	public float2 get_uvBottomRight() { }

	public float2 get_uvTopLeft() { }

	public float2 get_uvTopRight() { }

	public float2 get_vertexBottomLeft() { }

	public float2 get_vertexBottomRight() { }

	public float2 get_vertexTopLeft() { }

	public float2 get_vertexTopRight() { }

}

