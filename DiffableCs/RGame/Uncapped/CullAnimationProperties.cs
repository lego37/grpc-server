namespace Uncapped;

[DisplayName("Cull Animation")]
public class CullAnimationProperties : IEventProperty
{
	public AnimatorCullingMode CullModeStart; //Field offset: 0x10
	public AnimatorCullingMode CullModeEnd; //Field offset: 0x14

	public CullAnimationProperties() { }

	public virtual string ToString() { }

}

