namespace Uncapped;

[DisplayName("Clear Rooted VFX")]
public class ClearAttachedVFXEventConfig : UnitEventData
{
	[SerializeField]
	public ClearAttachedVFXPayload Data; //Field offset: 0x18

	public virtual bool IsValid
	{
		 get { } //Length: 101
	}

	public ClearAttachedVFXEventConfig() { }

	public virtual bool get_IsValid() { }

	public virtual string ToString() { }

	public virtual void Trigger(EventContext eventContext) { }

	private bool Validate(ref string errorMessage) { }

}

