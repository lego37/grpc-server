namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/Texture3D.h")]
public sealed class Texture3D : Texture
{

	public int depth
	{
		[NativeName("GetTextureLayerCount")]
		 get { } //Length: 78
	}

	public TextureFormat format
	{
		[NativeName("GetTextureFormat")]
		 get { } //Length: 78
	}

	public virtual bool isReadable
	{
		 get { } //Length: 78
	}

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, IntPtr nativeTex) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool createUninitialized) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount, IntPtr nativeTex, bool createUninitialized) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount, IntPtr nativeTex) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	public void Apply() { }

	[ExcludeFromDocs]
	public void Apply(bool updateMipmaps) { }

	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[FreeFunction(Name = "Texture3DScripting::Apply", HasExplicitThis = True)]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	public static Texture3D CreateExternalTexture(int width, int height, int depth, TextureFormat format, bool mipChain, IntPtr nativeTex) { }

	[NativeName("GetTextureLayerCount")]
	public int get_depth() { }

	[NativeName("GetTextureFormat")]
	public TextureFormat get_format() { }

	public virtual bool get_isReadable() { }

	private IntPtr GetImageDataPointer() { }

	public Color GetPixel(int x, int y, int z, int mipLevel) { }

	[ExcludeFromDocs]
	public Color GetPixel(int x, int y, int z) { }

	public Color GetPixelBilinear(float u, float v, float w, int mipLevel) { }

	[ExcludeFromDocs]
	public Color GetPixelBilinear(float u, float v, float w) { }

	[NativeName("GetPixelBilinear")]
	private Color GetPixelBilinearImpl(int mip, float u, float v, float w) { }

	private void GetPixelBilinearImpl_Injected(int mip, float u, float v, float w, out Color ret) { }

	public NativeArray<T> GetPixelData(int mipLevel) { }

	[NativeName("GetPixel")]
	private Color GetPixelImpl(int mip, int x, int y, int z) { }

	private void GetPixelImpl_Injected(int mip, int x, int y, int z, out Color ret) { }

	public Color[] GetPixels() { }

	[FreeFunction(Name = "Texture3DScripting::GetPixels", HasExplicitThis = True, ThrowsException = True)]
	public Color[] GetPixels(int miplevel) { }

	public Color32[] GetPixels32() { }

	[FreeFunction(Name = "Texture3DScripting::GetPixels32", HasExplicitThis = True, ThrowsException = True)]
	public Color32[] GetPixels32(int miplevel) { }

	private static void Internal_Create(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	[FreeFunction("Texture3DScripting::Create")]
	private static bool Internal_CreateImpl(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	public void SetPixel(int x, int y, int z, Color color, int mipLevel) { }

	[ExcludeFromDocs]
	public void SetPixel(int x, int y, int z, Color color) { }

	public void SetPixelData(T[] data, int mipLevel, int sourceDataStartIndex = 0) { }

	public void SetPixelData(NativeArray<T> data, int mipLevel, int sourceDataStartIndex = 0) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixelData", HasExplicitThis = True, ThrowsException = True)]
	private bool SetPixelDataImpl(IntPtr data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex = 0) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixelDataArray", HasExplicitThis = True, ThrowsException = True)]
	private bool SetPixelDataImplArray(Array data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex = 0) { }

	[NativeName("SetPixel")]
	private void SetPixelImpl(int mip, int x, int y, int z, Color color) { }

	private void SetPixelImpl_Injected(int mip, int x, int y, int z, ref Color color) { }

	public void SetPixels(Color[] colors) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixels", HasExplicitThis = True, ThrowsException = True)]
	public void SetPixels(Color[] colors, int miplevel) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixels32", HasExplicitThis = True, ThrowsException = True)]
	public void SetPixels32(Color32[] colors, int miplevel) { }

	public void SetPixels32(Color32[] colors) { }

	[FreeFunction("Texture3DScripting::UpdateExternalTexture", HasExplicitThis = True)]
	public void UpdateExternalTexture(IntPtr nativeTex) { }

	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }

}

