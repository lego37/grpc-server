namespace Doozy.Runtime.UIManager.Audio;

[AddComponentMenu("Signals/Signal To AudioSource")]
public class SignalToAudioSource : BaseStreamListener
{
	[SerializeField]
	private StreamId StreamId; //Field offset: 0x30
	[SerializeField]
	private AudioSource AudioSource; //Field offset: 0x38
	[CompilerGenerated]
	private SignalStream <stream>k__BackingField; //Field offset: 0x40

	public AudioSource audioSource
	{
		 get { } //Length: 5
	}

	public bool hasAudioSource
	{
		 get { } //Length: 202
	}

	public private SignalStream stream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public StreamId streamId
	{
		 get { } //Length: 5
	}

	public SignalToAudioSource() { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	public AudioSource get_audioSource() { }

	public bool get_hasAudioSource() { }

	[CompilerGenerated]
	public SignalStream get_stream() { }

	public StreamId get_streamId() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void ProcessSignal(Signal signal) { }

	[CompilerGenerated]
	private void set_stream(SignalStream value) { }

}

