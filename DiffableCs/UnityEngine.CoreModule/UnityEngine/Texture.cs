namespace UnityEngine;

[NativeHeader("Runtime/Streaming/TextureStreamingManager.h")]
[NativeHeader("Runtime/Graphics/Texture.h")]
[UsedByNativeCode]
public class Texture : object
{
	public static readonly int GenerateAllMips; //Field offset: 0x0

	internal ColorSpace activeTextureColorSpace
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements"}])]
		internal get { } //Length: 87
	}

	public int anisoLevel
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public override TextureDimension dimension
	{
		 get { } //Length: 78
		 set { } //Length: 62
	}

	public FilterMode filterMode
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public override GraphicsFormat graphicsFormat
	{
		 get { } //Length: 132
	}

	public override int height
	{
		 get { } //Length: 78
		 set { } //Length: 62
	}

	public override bool isReadable
	{
		 get { } //Length: 78
	}

	public float mipMapBias
	{
		 set { } //Length: 94
	}

	public int mipmapCount
	{
		[NativeName("GetMipmapCount")]
		 get { } //Length: 78
	}

	public Vector2 texelSize
	{
		[NativeName("GetTexelSize")]
		 get { } //Length: 97
	}

	public uint updateCount
	{
		 get { } //Length: 78
	}

	public override int width
	{
		 get { } //Length: 78
		 set { } //Length: 62
	}

	public TextureWrapMode wrapMode
	{
		[NativeName("GetWrapModeU")]
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public TextureWrapMode wrapModeU
	{
		 set { } //Length: 91
	}

	public TextureWrapMode wrapModeV
	{
		 set { } //Length: 91
	}

	public TextureWrapMode wrapModeW
	{
		 set { } //Length: 91
	}

	private static Texture() { }

	protected Texture() { }

	internal UnityException CreateNativeArrayLengthOverflowException() { }

	internal UnityException CreateNonReadableException(Texture t) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements"}])]
	internal ColorSpace get_activeTextureColorSpace() { }

	public int get_anisoLevel() { }

	public override TextureDimension get_dimension() { }

	public FilterMode get_filterMode() { }

	public override GraphicsFormat get_graphicsFormat() { }

	public override int get_height() { }

	public override bool get_isReadable() { }

	[NativeName("GetMipmapCount")]
	public int get_mipmapCount() { }

	[NativeName("GetTexelSize")]
	public Vector2 get_texelSize() { }

	private void get_texelSize_Injected(out Vector2 ret) { }

	public uint get_updateCount() { }

	public override int get_width() { }

	[NativeName("GetWrapModeU")]
	public TextureWrapMode get_wrapMode() { }

	private int GetDataHeight() { }

	private int GetDataWidth() { }

	private TextureDimension GetDimension() { }

	public IntPtr GetNativeTexturePtr() { }

	internal ulong GetPixelDataOffset(int mipLevel, int element = 0) { }

	internal ulong GetPixelDataSize(int mipLevel, int element = 0) { }

	internal TextureColorSpace GetTextureColorSpace(GraphicsFormat format) { }

	internal TextureColorSpace GetTextureColorSpace(bool linear) { }

	public void IncrementUpdateCount() { }

	[NativeMethod("GetActiveTextureColorSpace")]
	private int Internal_GetActiveTextureColorSpace() { }

	public void set_anisoLevel(int value) { }

	public override void set_dimension(TextureDimension value) { }

	public void set_filterMode(FilterMode value) { }

	public override void set_height(int value) { }

	public void set_mipMapBias(float value) { }

	public override void set_width(int value) { }

	public void set_wrapMode(TextureWrapMode value) { }

	public void set_wrapModeU(TextureWrapMode value) { }

	public void set_wrapModeV(TextureWrapMode value) { }

	public void set_wrapModeW(TextureWrapMode value) { }

	[FreeFunction("GetTextureStreamingManager().SetStreamingTextureMaterialDebugProperties")]
	public static void SetStreamingTextureMaterialDebugProperties() { }

	internal bool ValidateFormat(TextureFormat format) { }

	internal bool ValidateFormat(GraphicsFormat format, FormatUsage usage) { }

}

