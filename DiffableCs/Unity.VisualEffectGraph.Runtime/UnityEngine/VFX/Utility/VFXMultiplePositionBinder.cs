namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Multiple Position Binder")]
[VFXBinder("Point Cache/Multiple Position Binder")]
internal class VFXMultiplePositionBinder : VFXBinderBase
{
	[FormerlySerializedAs("PositionMapParameter")]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Texture2D"}])]
	public ExposedProperty PositionMapProperty; //Field offset: 0x28
	[FormerlySerializedAs("PositionCountParameter")]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Int32"}])]
	public ExposedProperty PositionCountProperty; //Field offset: 0x30
	public GameObject[] Targets; //Field offset: 0x38
	public bool EveryFrame; //Field offset: 0x40
	private Texture2D positionMap; //Field offset: 0x48
	private int count; //Field offset: 0x50

	public VFXMultiplePositionBinder() { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnEnable() { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateTexture() { }

}

