namespace UnityEngine.Rendering.HighDefinition.Compositor;

[HideInInspector]
internal sealed class ChromaKeying : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<CompositionFilter> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Render>b__7_0(CompositionFilter x) { }

	}

	public class ShaderIDs
	{
		public static readonly int k_KeyColor; //Field offset: 0x0
		public static readonly int k_KeyParams; //Field offset: 0x4
		public static readonly int k_InputTexture; //Field offset: 0x8

		private static ShaderIDs() { }

		public ShaderIDs() { }

	}

	public BoolParameter activate; //Field offset: 0x48
	private Material m_Material; //Field offset: 0x50

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public ChromaKeying() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

