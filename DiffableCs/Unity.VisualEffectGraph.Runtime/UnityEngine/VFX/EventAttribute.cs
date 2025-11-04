namespace UnityEngine.VFX;

internal abstract class EventAttribute
{
	public ExposedProperty id; //Field offset: 0x10

	protected EventAttribute() { }

	public abstract bool ApplyToVFX(VFXEventAttribute eventAttribute) { }

}

