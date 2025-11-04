namespace UnityEngine.Rendering.HighDefinition.Compositor;

[HideInInspector]
internal sealed class AlphaInjection : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<CompositionFilter> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Render>b__6_0(CompositionFilter x) { }

	}

	public class ShaderIDs
	{
		public static readonly int k_AlphaTexture; //Field offset: 0x0
		public static readonly int k_InputTexture; //Field offset: 0x4

		private static ShaderIDs() { }

		public ShaderIDs() { }

	}

	private Material m_Material; //Field offset: 0x48

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public AlphaInjection() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

