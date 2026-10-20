namespace Uncapped;

[DisplayName("Play Instanced VFX")]
public class InstancedVFXEventConfig : UnitEventData
{
	[SerializeField]
	public InstancedVFXPayload Data; //Field offset: 0x18

	public virtual bool IsValid
	{
		 get { } //Length: 202
	}

	public InstancedVFXEventConfig() { }

	public virtual bool get_IsValid() { }

	public virtual string ToString() { }

	public virtual void Trigger(EventContext eventContext) { }

	private bool Validate(ref string errorMessage) { }

}

