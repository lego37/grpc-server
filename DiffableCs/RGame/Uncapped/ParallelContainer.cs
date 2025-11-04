namespace Uncapped;

[CreateAssetMenu(fileName = "ParallelContainer", menuName = "Scriptable Objects/Sound/Containers/ParallelContainer", order = 1)]
public class ParallelContainer : AudioContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SoundCollection, IEnumerable`1<SoundClip>> <>9__8_0; //Field offset: 0x8
		public static Func<SoundClip, Single> <>9__8_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<SoundClip> <PlayLengthUI>b__8_0(SoundCollection sc) { }

		internal float <PlayLengthUI>b__8_1(SoundClip clip) { }

	}

	public SoundCollection[] SoundCollections; //Field offset: 0x50
	public LocalizedSoundCollectionAccess[] LocalizedSoundCollections; //Field offset: 0x58
	[FormerlySerializedAs("_children")]
	public AudioContainer[] Children; //Field offset: 0x60
	protected Int32[] _childrenHashes; //Field offset: 0x68
	private Int32[] _soundCollectionsHashes; //Field offset: 0x70
	private Int32[] _localizedSoundCollectionsHashes; //Field offset: 0x78

	public ParallelContainer() { }

	public virtual AudioContainerState CreateAudioState(AudioManager audioManager, AudioSourceManager audioSourceManager) { }

	protected virtual bool OnlySupportOneSoundCollection(ref string errorMessage, ref Nullable<InfoMessageType>& messageType) { }

	[ExecuteInEditMode]
	protected virtual void OnValidate() { }

	public virtual float PlayLengthUI() { }

	protected virtual bool ShowResumeOption() { }

}

