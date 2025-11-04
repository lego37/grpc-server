namespace Uncapped;

[DisplayName("Play VFX")]
public class VisualEffectEventConfig : LoopEventData<VisualEffectEventConfig>
{
	[CompilerGenerated]
	private sealed class <>c__10
	{
		public static readonly <>c__10<T> <>9; //Field offset: 0x0
		public static Func<IVisualEffectEventProperty, Boolean> <>9__10_0; //Field offset: 0x0

		private static <>c__10`1() { }

		public <>c__10`1() { }

		internal bool <HasProperty>b__10_0(IVisualEffectEventProperty x) { }

	}

	[HideInScriptableObject]
	[SerializeField]
	private Transform _attachTo; //Field offset: 0x18
	[FilterByLocalPrefab]
	public IntKey<TransformLabel> AttachTo; //Field offset: 0x20
	[SerializeField]
	private VisualEffect[] _visualEffects; //Field offset: 0x28
	[SerializeReference]
	public IVisualEffectEventProperty[] Properties; //Field offset: 0x30

	public virtual bool IsValid
	{
		 get { } //Length: 3
	}

	public VisualEffectEventConfig() { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public virtual bool get_IsValid() { }

	public Transform GetAttachToTransform(EventContext eventContext) { }

	public virtual bool HasProperty() { }

	public void Play(EventContext eventContext, List<Int32> activeVfx) { }

	public virtual void Trigger(EventContext eventContext) { }

}

