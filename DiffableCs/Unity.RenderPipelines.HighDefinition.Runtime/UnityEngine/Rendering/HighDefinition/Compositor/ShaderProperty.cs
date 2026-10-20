namespace UnityEngine.Rendering.HighDefinition.Compositor;

internal class ShaderProperty
{
	public string propertyName; //Field offset: 0x10
	public ShaderPropertyType propertyType; //Field offset: 0x18
	public Vector4 value; //Field offset: 0x1C
	public Vector2 rangeLimits; //Field offset: 0x2C
	public ShaderPropertyFlags flags; //Field offset: 0x34
	public bool canBeUsedAsRT; //Field offset: 0x38

	public ShaderProperty() { }

	public static ShaderProperty Create(Shader shader, Material material, int index) { }

}

