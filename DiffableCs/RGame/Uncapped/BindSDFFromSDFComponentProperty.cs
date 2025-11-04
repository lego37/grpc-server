namespace Uncapped;

public struct BindSDFFromSDFComponentProperty : IVisualEffectEventProperty, IEventProperty
{
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"Texture3D"}])]
	public ExposedProperty SDFProperty; //Field offset: 0x0

	private override void Uncapped.IVisualEffectEventProperty.PostSpawnApply(EventContext eventContext, VisualEffect ve) { }

	private override void Uncapped.IVisualEffectEventProperty.PreSpawnApply(EventContext eventContext) { }

}

