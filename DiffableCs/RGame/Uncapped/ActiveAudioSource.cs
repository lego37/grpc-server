namespace Uncapped;

public class ActiveAudioSource
{
	public PoolObject<AudioSource> AudioSource; //Field offset: 0x10
	public float FadeGoalVolume; //Field offset: 0x20
	public float FadeFromVolume; //Field offset: 0x24
	public float FadeOutVolume; //Field offset: 0x28
	public AudioSourceState State; //Field offset: 0x2C
	public double FadeInTime; //Field offset: 0x30
	public double FadeInStartTime; //Field offset: 0x38
	public double FadeOutTime; //Field offset: 0x40
	public double FadeOutStartTime; //Field offset: 0x48
	public SoundEventType SoundEventType; //Field offset: 0x50
	public LostOwnerReleaseBehaviour LostOwnerBehaviour; //Field offset: 0x54
	public string TriggerName; //Field offset: 0x58
	public float Pitch; //Field offset: 0x60
	public IntKey<TransformLabel> AttachTo; //Field offset: 0x64
	public float PlaybackOffset; //Field offset: 0x68
	private Id _id; //Field offset: 0x6C

	public AudioClip Clip
	{
		 get { } //Length: 126
		 set { } //Length: 141
	}

	public double ElapsedFadeInTime
	{
		 get { } //Length: 80
	}

	public double ElapsedFadeOutTime
	{
		 get { } //Length: 80
	}

	public Id ID
	{
		 get { } //Length: 4
	}

	public ActiveAudioSource() { }

	internal void AssignId(IdRegistry registry) { }

	public void Clean() { }

	public void FadeIn(double scheduledDspTime = 0, float fadeInTime = 0,1, float fadeFromVolume = 0) { }

	public void FadeOut(float fadeOutTime = 0,1) { }

	public void FadeToVolume(float fadeFromVolume, float fadeToVolume) { }

	public AudioClip get_Clip() { }

	public double get_ElapsedFadeInTime() { }

	public double get_ElapsedFadeOutTime() { }

	public Id get_ID() { }

	public double GetEndTime() { }

	public double GetPlayLength() { }

	public double GetStartTime() { }

	internal void Init(PoolObject<AudioSource> audioSource, float pitch) { }

	public bool IsFinished() { }

	internal void ReleaseId(IdRegistry registry) { }

	public void ScheduleEndTime(double endTime, float fadeOutTime = 0,1) { }

	public void set_Clip(AudioClip value) { }

	public void StopPlaying() { }

	public void StopScheduled(double stopAt) { }

}

