namespace Uncapped;

[CreateAssetMenu(fileName = "RandomContainer", menuName = "Scriptable Objects/Sound/Containers/RandomContainer", order = 1)]
public class RandomContainer : AudioContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RandomClip, Single> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <PlayLengthUI>b__4_0(RandomClip sc) { }

	}

	public RandomClip[] RandomClips; //Field offset: 0x50
	public RandomStyle DefaultRandomStyle; //Field offset: 0x58
	public int DontRepeatLastNClips; //Field offset: 0x5C

	public RandomContainer() { }

	public virtual AudioContainerState CreateAudioState(AudioManager audioManager, AudioSourceManager audioSourceManager) { }

	[ExecuteInEditMode]
	protected virtual void OnValidate() { }

	public virtual float PlayLengthUI() { }

}

