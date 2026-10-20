namespace Uncapped;

[DisplayName("Tracer")]
public class TracerEffectEventConfig : LoopEventData<TracerEffectEventConfig>
{
	[FilterByLocalPrefab]
	public IntKey<TransformLabel> AttachTo; //Field offset: 0x18
	public int VolleyCount; //Field offset: 0x1C
	public bool UseFOV; //Field offset: 0x20
	public float HalfFOV; //Field offset: 0x24
	[SerializeField]
	private VisualEffect _muzzleEffect; //Field offset: 0x28
	[SerializeField]
	private VisualEffect _tracerEffect; //Field offset: 0x30
	[SerializeField]
	private VisualEffect _impactEffect; //Field offset: 0x38
	[SerializeField]
	public TracerData Data; //Field offset: 0x40

	public VisualEffect ImpactEffect
	{
		 get { } //Length: 5
	}

	public virtual bool IsValid
	{
		 get { } //Length: 3
	}

	public VisualEffect MuzzleEffect
	{
		 get { } //Length: 5
	}

	public VisualEffect TracerEffect
	{
		 get { } //Length: 5
	}

	public TracerEffectEventConfig() { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public VisualEffect get_ImpactEffect() { }

	public virtual bool get_IsValid() { }

	public VisualEffect get_MuzzleEffect() { }

	public VisualEffect get_TracerEffect() { }

	public virtual bool HasProperty() { }

	public virtual void Trigger(EventContext eventContext) { }

	private bool Validate(ref string errorMessage) { }

}

