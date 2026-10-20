namespace UnityEngine.Rendering.HighDefinition.Compositor;

internal class CompositionProfile : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public CompositionProfile <>4__this; //Field offset: 0x10
		public CompositionManager compositor; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public int j; //Field offset: 0x10
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass1_1() { }

		internal bool <AddPropertiesFromShaderAndMaterial>b__0(string x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_2
	{
		public int j; //Field offset: 0x10
		public <>c__DisplayClass1_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass1_2() { }

		internal bool <AddPropertiesFromShaderAndMaterial>b__1(string x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ShaderProperty sp; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <AddShaderProperty>b__0(ShaderProperty s) { }

		internal bool <AddShaderProperty>b__1(CompositorLayer s) { }

	}

	[SerializeField]
	private List<ShaderProperty> m_ShaderProperties; //Field offset: 0x18

	public CompositionProfile() { }

	public void AddPropertiesFromShaderAndMaterial(CompositionManager compositor, Shader shader, Material material) { }

	public void AddShaderProperty(CompositionManager compositor, ShaderProperty sp) { }

	public void CopyPropertiesToMaterial(Material material) { }

}

