namespace UnityEngine;

[NativeHeader("TerrainScriptingClasses.h")]
[NativeHeader("Modules/Terrain/Public/TerrainLayerScriptingInterface.h")]
[UsedByNativeCode]
public sealed class TerrainLayer : object
{

	public Vector4 diffuseRemapMax
	{
		 get { } //Length: 102
		 set { } //Length: 93
	}

	public Vector4 diffuseRemapMin
	{
		 get { } //Length: 102
		 set { } //Length: 93
	}

	public Texture2D diffuseTexture
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public Vector4 maskMapRemapMax
	{
		 get { } //Length: 102
		 set { } //Length: 93
	}

	public Vector4 maskMapRemapMin
	{
		 get { } //Length: 102
		 set { } //Length: 93
	}

	public Texture2D maskMapTexture
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public float metallic
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public Texture2D normalMapTexture
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public float normalScale
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public float smoothness
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	[NativeProperty("SpecularColor")]
	public Color specular
	{
		 get { } //Length: 102
		 set { } //Length: 93
	}

	public Vector2 tileOffset
	{
		 get { } //Length: 97
		 set { } //Length: 88
	}

	public Vector2 tileSize
	{
		 get { } //Length: 97
		 set { } //Length: 88
	}

	public TerrainLayer() { }

	public Vector4 get_diffuseRemapMax() { }

	private void get_diffuseRemapMax_Injected(out Vector4 ret) { }

	public Vector4 get_diffuseRemapMin() { }

	private void get_diffuseRemapMin_Injected(out Vector4 ret) { }

	public Texture2D get_diffuseTexture() { }

	public Vector4 get_maskMapRemapMax() { }

	private void get_maskMapRemapMax_Injected(out Vector4 ret) { }

	public Vector4 get_maskMapRemapMin() { }

	private void get_maskMapRemapMin_Injected(out Vector4 ret) { }

	public Texture2D get_maskMapTexture() { }

	public float get_metallic() { }

	public Texture2D get_normalMapTexture() { }

	public float get_normalScale() { }

	public float get_smoothness() { }

	public Color get_specular() { }

	private void get_specular_Injected(out Color ret) { }

	public Vector2 get_tileOffset() { }

	private void get_tileOffset_Injected(out Vector2 ret) { }

	public Vector2 get_tileSize() { }

	private void get_tileSize_Injected(out Vector2 ret) { }

	[FreeFunction("TerrainLayerScriptingInterface::Create")]
	private static void Internal_Create(TerrainLayer layer) { }

	public void set_diffuseRemapMax(Vector4 value) { }

	private void set_diffuseRemapMax_Injected(ref Vector4 value) { }

	public void set_diffuseRemapMin(Vector4 value) { }

	private void set_diffuseRemapMin_Injected(ref Vector4 value) { }

	public void set_diffuseTexture(Texture2D value) { }

	public void set_maskMapRemapMax(Vector4 value) { }

	private void set_maskMapRemapMax_Injected(ref Vector4 value) { }

	public void set_maskMapRemapMin(Vector4 value) { }

	private void set_maskMapRemapMin_Injected(ref Vector4 value) { }

	public void set_maskMapTexture(Texture2D value) { }

	public void set_metallic(float value) { }

	public void set_normalMapTexture(Texture2D value) { }

	public void set_normalScale(float value) { }

	public void set_smoothness(float value) { }

	public void set_specular(Color value) { }

	private void set_specular_Injected(ref Color value) { }

	public void set_tileOffset(Vector2 value) { }

	private void set_tileOffset_Injected(ref Vector2 value) { }

	public void set_tileSize(Vector2 value) { }

	private void set_tileSize_Injected(ref Vector2 value) { }

}

