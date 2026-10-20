namespace Uncapped;

[DisplayName("Toggle Game Object")]
public class ActivateTransformLabelEventConfig : UnitEventData
{
	public IntKey<TransformLabel> TransformLabel; //Field offset: 0x18
	[HideInInspector]
	[Tooltip("If true, activates transform's gameobject, if false de-activates transform's gameobject")]
	public bool Activate; //Field offset: 0x1C

	public virtual bool IsValid
	{
		 get { } //Length: 101
	}

	public ActivateTransformLabelEventConfig() { }

	public virtual bool get_IsValid() { }

	public Transform GetAttachToTransform(EventContext eventContext) { }

	public virtual void Trigger(EventContext eventContext) { }

}

