namespace Uncapped;

public class VFXAnimationClipBinder : VFXBinderBase, IAnimationSyncControl
{
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Single"}])]
	public ExposedProperty AnimatedVfxProperty; //Field offset: 0x28
	private float _currentAnimatedValue; //Field offset: 0x30
	private VisualEffect _visualEffect; //Field offset: 0x38

	public VFXAnimationClipBinder() { }

	protected virtual void Awake() { }

	public virtual bool IsValid(VisualEffect component) { }

	public override void OnAnimationSyncEnd() { }

	public override void OnAnimationSyncStart() { }

	public override void OnAnimationSyncUpdate(float animationValue) { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

