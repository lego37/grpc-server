namespace Uncapped;

[DisplayName("Play Audio")]
public class AudioEventConfig : LoopEventData<AudioEventConfig>
{
	[CompilerGenerated]
	private sealed class <>c__12
	{
		public static readonly <>c__12<T> <>9; //Field offset: 0x0
		public static Func<IAudioProperty, Boolean> <>9__12_0; //Field offset: 0x0

		private static <>c__12`1() { }

		public <>c__12`1() { }

		internal bool <HasProperty>b__12_0(IAudioProperty x) { }

	}

	[FilterByLocalPrefab]
	public IntKey<TransformLabel> AttachTo; //Field offset: 0x18
	public AudioContainer AudioContainer; //Field offset: 0x20
	public AudioChannelType AudioChannelType; //Field offset: 0x28
	public SoundEventType SoundEventType; //Field offset: 0x2C
	[SerializeReference]
	public IAudioProperty[] Properties; //Field offset: 0x30

	public virtual bool IsValid
	{
		 get { } //Length: 264
	}

	public AudioEventConfig() { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public virtual bool get_IsValid() { }

	public virtual bool HasProperty() { }

	public PlaybackContextHandle Play(EventContext eventContext) { }

	public virtual void Trigger(EventContext eventContext) { }

	private bool ValidAudioChannelType() { }

	private bool ValidSoundEventType() { }

}

