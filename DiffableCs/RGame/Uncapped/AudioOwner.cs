namespace Uncapped;

public class AudioOwner
{
	private int _id; //Field offset: 0x10
	private ITransformProvider _transformProvider; //Field offset: 0x18
	private AudioManager _audioManager; //Field offset: 0x20
	private AudioSourceManager _audioSourceManager; //Field offset: 0x28
	private List<PlaybackContextHandle> _activePlayback; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"setId", "context"}])]
	private List<ValueTuple`2<Int32, PlaybackContextHandle>> _seamlessTransitionPlayback; //Field offset: 0x38

	public int ID
	{
		 get { } //Length: 112
	}

	public AudioOwner() { }

	public bool AnyActiveSound() { }

	public void AttachToAudioOwner(ActiveAudioSource audio) { }

	public void FadeToVolume(float from, float to) { }

	public int get_ID() { }

	public float GetGoalVolume() { }

	public string GetPlayingName() { }

	public float GetVolume() { }

	public void Init(int id, ITransformProvider transformProvider) { }

	public bool RegisterAudioManager(AudioManager am) { }

	public void Release(bool stopAbruptly, float fadeoutTime = 0,1) { }

	private void RemoveUnused(List<ValueTuple`2<Int32, PlaybackContextHandle>> handles) { }

	private void RemoveUnused(List<PlaybackContextHandle> handles) { }

	public void StopAll() { }

	public void Track(PlaybackContext playback, AudioSourceManager audioSourceManager) { }

	public void TrackSeamlessTransition(PlaybackContextHandle handle, int eventHashCode) { }

	public void TransferTo(PlaybackContext playback, AudioOwner transferTo) { }

	public double TransitionEndTime(int lookupSetId) { }

}

