namespace Uncapped;

public class PlaybackContext
{
	public PlaybackContextHandle Id; //Field offset: 0x10
	public Nullable<Int32> AudioOwner; //Field offset: 0x14
	public AudioContainerState SoundState; //Field offset: 0x20
	public SoundEventType SoundEventType; //Field offset: 0x28
	public AudioChannelType AudioChannelType; //Field offset: 0x2C
	public LostOwnerReleaseBehaviour LostOwnerBehaviour; //Field offset: 0x30
	public Nullable<Vector3> PlayPosition; //Field offset: 0x34
	public double StartTime; //Field offset: 0x48
	public double EndTime; //Field offset: 0x50
	public IntKey<TransformLabel> AttachTo; //Field offset: 0x58
	public Nullable<PlaybackContextHandle> Parent; //Field offset: 0x5C
	public List<PlaybackContextHandle> Childs; //Field offset: 0x68
	public double LongestPlayTime; //Field offset: 0x70
	public double PlaybackDelay; //Field offset: 0x78
	public float PlaybackOffset; //Field offset: 0x80
	public FixedCapacityArray<UInt32> ActiveAudioSources; //Field offset: 0x88
	private int _currentLoopCount; //Field offset: 0x90

	public int LoopedCount
	{
		 get { } //Length: 7
	}

	public PlaybackContext() { }

	public int get_LoopedCount() { }

	public double GetEndTime(AudioSourceManager asm) { }

	public float GetProgress(AudioSourceManager asm) { }

	public void Init(Id assignId) { }

	public void Looped() { }

	public bool ShouldLoop(IAudioManager am) { }

}

