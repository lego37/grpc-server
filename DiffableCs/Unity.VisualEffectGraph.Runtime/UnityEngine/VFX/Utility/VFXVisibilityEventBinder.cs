namespace UnityEngine.VFX.Utility;

[RequireComponent(typeof(Renderer))]
internal class VFXVisibilityEventBinder : VFXEventBinderBase
{
	internal enum Activation
	{
		OnBecameVisible = 0,
		OnBecameInvisible = 1,
	}

	public Activation activation; //Field offset: 0x38

	public VFXVisibilityEventBinder() { }

	private void OnBecameInvisible() { }

	private void OnBecameVisible() { }

	protected virtual void SetEventAttribute(Object[] parameters) { }

}

