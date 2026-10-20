namespace Uncapped;

[CreateAssetMenu(fileName = "LoopContainer", menuName = "Scriptable Objects/Sound/Containers/LoopContainer", order = 1)]
public class LoopContainer : AudioContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SoundClip, Single> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <PlayLengthUI>b__11_0(SoundClip clip) { }

	}

	[Tooltip("Make it loop... forever!")]
	public bool LoopIndefinitely; //Field offset: 0x50
	[Tooltip("The number of times this Sound Collection loops from one play request.")]
	public int LoopCount; //Field offset: 0x54
	[Tooltip("Should we override loop playback behavior?")]
	public bool EnableLoopOverride; //Field offset: 0x58
	[Tooltip("Range in milliseconds for override of next loop playback - will playback at time specified instead of playback time + loop delay.")]
	public Vector2 LoopOverrideRange; //Field offset: 0x5C
	[Tooltip("Range in milliseconds for amount of delay between loops. Negative value cuts into playing clip!")]
	public Vector2 LoopDelay; //Field offset: 0x64
	public SoundCollection SoundCollection; //Field offset: 0x70
	public LocalizedSoundCollectionAccess LocalizedSoundCollection; //Field offset: 0x78
	private int _soundCollectionsHashe; //Field offset: 0x80
	private int _localizedSoundCollectionsHashe; //Field offset: 0x84

	public LoopContainer() { }

	public virtual AudioContainerState CreateAudioState(AudioManager audioManager, AudioSourceManager audioSourceManager) { }

	protected virtual bool OnlySupportOneSoundCollection(ref string errorMessage, ref Nullable<InfoMessageType>& messageType) { }

	[ExecuteInEditMode]
	protected void OnValidate() { }

	public virtual float PlayLengthUI() { }

	protected virtual bool ShowResumeOption() { }

}

