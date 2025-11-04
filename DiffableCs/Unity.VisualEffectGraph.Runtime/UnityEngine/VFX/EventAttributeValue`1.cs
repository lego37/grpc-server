namespace UnityEngine.VFX;

internal abstract class EventAttributeValue : EventAttribute
{
	private readonly Func<VFXEventAttribute, Int32, Boolean> m_HasFunc; //Field offset: 0x0
	private readonly Action<VFXEventAttribute, Int32, T> m_ApplyFunc; //Field offset: 0x0
	public T value; //Field offset: 0x0

	protected EventAttributeValue`1(Func<VFXEventAttribute, Int32, Boolean> hasFunc, Action<VFXEventAttribute, Int32, T> applyFunc) { }

	public virtual bool ApplyToVFX(VFXEventAttribute eventAttribute) { }

}

