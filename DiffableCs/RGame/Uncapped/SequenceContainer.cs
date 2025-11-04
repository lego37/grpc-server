namespace Uncapped;

[CreateAssetMenu(fileName = "SequenceContainer", menuName = "Scriptable Objects/Sound/Containers/SequenceContainer", order = 1)]
public class SequenceContainer : AudioContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SequenceClip, Single> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <PlayLengthUI>b__4_0(SequenceClip clip) { }

	}

	[SerializeField]
	private SequenceClip[] _sequenceClips; //Field offset: 0x50

	public SequenceClip[] SequenceClips
	{
		 get { } //Length: 5
	}

	public SequenceContainer() { }

	public virtual AudioContainerState CreateAudioState(AudioManager audioManager, AudioSourceManager audioSourceManager) { }

	public SequenceClip[] get_SequenceClips() { }

	public virtual float PlayLengthUI() { }

}

