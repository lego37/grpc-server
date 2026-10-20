namespace Uncapped;

[DisplayName("Play Announcer Alert")]
public class AlertManagerEventConfig : UnitEventData
{
	[CompilerGenerated]
	private sealed class <>c__5
	{
		public static readonly <>c__5<T> <>9; //Field offset: 0x0
		public static Func<IAudioProperty, Boolean> <>9__5_0; //Field offset: 0x0

		private static <>c__5`1() { }

		public <>c__5`1() { }

		internal bool <HasProperty>b__5_0(IAudioProperty x) { }

	}

	[FilterByLocalPrefab]
	public IntKey<TransformLabel> AttachTo; //Field offset: 0x18
	public IntKey<AlertEvent> AlertEvent; //Field offset: 0x1C
	[SerializeReference]
	public IAudioProperty[] Properties; //Field offset: 0x20

	public virtual bool IsValid
	{
		 get { } //Length: 177
	}

	public AlertManagerEventConfig() { }

	public virtual bool get_IsValid() { }

	public virtual bool HasProperty() { }

	public virtual void Trigger(EventContext eventContext) { }

}

