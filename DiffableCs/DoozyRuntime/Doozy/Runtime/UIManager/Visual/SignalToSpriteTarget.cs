namespace Doozy.Runtime.UIManager.Visual;

[AddComponentMenu("Signals/Signal To SpriteTarget")]
public class SignalToSpriteTarget : BaseStreamListener
{
	[SerializeField]
	private StreamId StreamId; //Field offset: 0x30
	[SerializeField]
	private ReactorSpriteTarget SpriteTarget; //Field offset: 0x38
	[CompilerGenerated]
	private SignalStream <stream>k__BackingField; //Field offset: 0x40

	public bool hasSpriteTarget
	{
		 get { } //Length: 202
	}

	public ReactorSpriteTarget spriteTarget
	{
		 get { } //Length: 5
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

	public SignalToSpriteTarget() { }

	private void Awake() { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	public void FindTarget() { }

	public bool get_hasSpriteTarget() { }

	public ReactorSpriteTarget get_spriteTarget() { }

	[CompilerGenerated]
	public SignalStream get_stream() { }

	public StreamId get_streamId() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void ProcessSignal(Signal signal) { }

	[CompilerGenerated]
	private void set_stream(SignalStream value) { }

	public void SetSprite(Sprite sprite) { }

}

