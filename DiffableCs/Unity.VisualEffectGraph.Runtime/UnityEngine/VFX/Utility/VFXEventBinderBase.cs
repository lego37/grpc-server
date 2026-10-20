namespace UnityEngine.VFX.Utility;

internal abstract class VFXEventBinderBase : MonoBehaviour
{
	[SerializeField]
	protected VisualEffect target; //Field offset: 0x20
	public string EventName; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	protected VFXEventAttribute eventAttribute; //Field offset: 0x30

	protected VFXEventBinderBase() { }

	protected override void OnEnable() { }

	private void OnValidate() { }

	protected void SendEventToVisualEffect(Object[] parameters) { }

	protected abstract void SetEventAttribute(Object[] parameters = null) { }

	private void UpdateCacheEventAttribute() { }

}

