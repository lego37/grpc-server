namespace UnityEngine.VFX;

[TrackBindingType(typeof(VisualEffect))]
[TrackClipType(typeof(VisualEffectControlClip))]
[TrackColor(0.5990566, 0.9038978, 1)]
internal class VisualEffectControlTrack : TrackAsset
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TimelineClip, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OnBeforeTrackSerialize>b__5_0(TimelineClip x) { }

	}

	internal enum ReinitMode
	{
		None = 0,
		OnBindingEnable = 1,
		OnBindingDisable = 2,
		OnBindingEnableOrDisable = 3,
	}

	private const int kCurrentVersion = 1; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	private int m_VFXVersion; //Field offset: 0xA0
	[NotKeyable]
	[SerializeField]
	public ReinitMode reinit; //Field offset: 0xA4

	public VisualEffectControlTrack() { }

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	public virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	public bool IsUpToDate() { }

	protected virtual void OnBeforeTrackSerialize() { }

}

