namespace Uncapped;

[DisplayName("Change Shader Property")]
public class MaterialPropertyEffectEventConfig : LoopEventData<MaterialPropertyEffectEventConfig>
{
	public IntKey<MaterialPropertyTween> MaterialProperty; //Field offset: 0x18
	[SerializeReference]
	public IDuration Duration; //Field offset: 0x20
	[Tooltip("If True, Animation Curve of the material property does not loop, and only play from 0% to 100%")]
	public bool StretchToFit; //Field offset: 0x28

	public virtual bool IsValid
	{
		 get { } //Length: 3
	}

	public MaterialPropertyEffectEventConfig() { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public virtual bool get_IsValid() { }

	public virtual bool HasProperty() { }

	public virtual void Trigger(EventContext eventContext) { }

}

