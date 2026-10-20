namespace UnityEngine.VFX;

internal class VisualEffectControlClip : PlayableAsset, ITimelineClipAsset
{
	internal struct ClipEvent
	{
		public static Color defaultEditorColor; //Field offset: 0x0
		public Color editorColor; //Field offset: 0x0
		public VisualEffectPlayableSerializedEventNoColor enter; //Field offset: 0x10
		public VisualEffectPlayableSerializedEventNoColor exit; //Field offset: 0x30

		private static ClipEvent() { }

	}

	internal struct PrewarmClipSettings
	{
		public bool enable; //Field offset: 0x0
		public uint stepCount; //Field offset: 0x4
		public float deltaTime; //Field offset: 0x8
		public ExposedProperty eventName; //Field offset: 0x10

	}

	internal enum ReinitMode
	{
		None = 0,
		OnExitClip = 1,
		OnEnterClip = 2,
		OnEnterOrExitClip = 3,
	}

	[CompilerGenerated]
	private double <clipStart>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private double <clipEnd>k__BackingField; //Field offset: 0x20
	[NotKeyable]
	public bool scrubbing; //Field offset: 0x28
	[NotKeyable]
	public uint startSeed; //Field offset: 0x2C
	[NotKeyable]
	public ReinitMode reinit; //Field offset: 0x30
	[NotKeyable]
	public PrewarmClipSettings prewarm; //Field offset: 0x38
	[NotKeyable]
	public List<ClipEvent> clipEvents; //Field offset: 0x50
	[NotKeyable]
	public List<VisualEffectPlayableSerializedEvent> singleEvents; //Field offset: 0x58

	public override ClipCaps clipCaps
	{
		 get { } //Length: 3
	}

	public double clipEnd
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public double clipStart
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public VisualEffectControlClip() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	public override ClipCaps get_clipCaps() { }

	[CompilerGenerated]
	public double get_clipEnd() { }

	[CompilerGenerated]
	public double get_clipStart() { }

	[CompilerGenerated]
	public void set_clipEnd(double value) { }

	[CompilerGenerated]
	public void set_clipStart(double value) { }

}

