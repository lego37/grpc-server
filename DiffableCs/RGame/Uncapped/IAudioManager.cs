namespace Uncapped;

public interface IAudioManager
{

	public void CancelPlayback(PlaybackContextHandle lookup, bool stopNow) { }

	public AudioOwner GetOwner(int ownerId) { }

	public PlaybackContextHandle PlayAudio(AudioOwner audioOwner, AudioContainerState soundCollection, double scheduledDspTime = 0, AudioChannelType audioChannelType = 0, SoundEventType soundEventType = 0, LostOwnerReleaseBehaviour lostOwnerBehaviour = 0, Nullable<Vector3> soundPosition = null, IntKey<TransformLabel> attachTo = null) { }

	public void PlayAudioConfirmation(AbilityGroupType abilityGroupType, Vector3 position) { }

	public AudioContainerState RegisterAudioContainer(AudioContainer definition) { }

	public void RegisterOwner(AudioOwner owner) { }

	public PlaybackContext Resolve(PlaybackContextHandle handle) { }

	public void UpdateAudioMixerValue(string exposedParameter, float value) { }

}

