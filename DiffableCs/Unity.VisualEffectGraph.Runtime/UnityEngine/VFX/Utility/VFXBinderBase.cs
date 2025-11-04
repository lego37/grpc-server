namespace UnityEngine.VFX.Utility;

[ExecuteAlways]
[RequireComponent(typeof(VFXPropertyBinder))]
public abstract class VFXBinderBase : MonoBehaviour
{
	protected VFXPropertyBinder binder; //Field offset: 0x20

	protected VFXBinderBase() { }

	protected override void Awake() { }

	public abstract bool IsValid(VisualEffect component) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void Reset() { }

	public virtual string ToString() { }

	public abstract void UpdateBinding(VisualEffect component) { }

}

