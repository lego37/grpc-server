namespace Uncapped;

public class MateralPropertyLoopHandle : IEventHandle, IDisposable
{
	internal class PlaybackData : IDisposable
	{
		private Id _eventOwnerId; //Field offset: 0x10
		private uint _entityId; //Field offset: 0x14
		private MaterialPropertyEffectComponent _materialTarget; //Field offset: 0x18
		private MaterialPropertyTweenDefinition _effect; //Field offset: 0x20
		private Nullable<Single> _duration; //Field offset: 0x28
		private bool _useDefaultCurveTime; //Field offset: 0x30
		private bool _stretchToFit; //Field offset: 0x31
		public float CurrentShaderValue; //Field offset: 0x34
		public float PassedTime; //Field offset: 0x38

		public Nullable<Single> Duration
		{
			 get { } //Length: 5
		}

		public MaterialPropertyTweenDefinition Effect
		{
			 get { } //Length: 5
		}

		public uint EntityId
		{
			 get { } //Length: 4
		}

		public Id EventOwnerId
		{
			 get { } //Length: 112
		}

		public MaterialPropertyEffectComponent MaterialTarget
		{
			 get { } //Length: 5
		}

		public bool StretchToFit
		{
			 get { } //Length: 5
		}

		public bool UseDefaultCurveTime
		{
			 get { } //Length: 5
		}

		public PlaybackData() { }

		public static PlaybackData Create(EventContext eventContext, MaterialPropertyEffectEventConfig materialEffectConfig, MaterialPropertyEffectComponent materialTarget, Nullable<Single> duration) { }

		public override void Dispose() { }

		public Nullable<Single> get_Duration() { }

		public MaterialPropertyTweenDefinition get_Effect() { }

		public uint get_EntityId() { }

		public Id get_EventOwnerId() { }

		public MaterialPropertyEffectComponent get_MaterialTarget() { }

		public bool get_StretchToFit() { }

		public bool get_UseDefaultCurveTime() { }

		public bool IsInfinite() { }

	}

	[CompilerGenerated]
	private MaterialPropertyEffectEventConfig <Config>k__BackingField; //Field offset: 0x10
	public List<PlaybackData> ActiveMaterialEffectHandle; //Field offset: 0x18
	private Nullable<Single> _startDuration; //Field offset: 0x20
	private float _startTime; //Field offset: 0x28

	public private MaterialPropertyEffectEventConfig Config
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public MateralPropertyLoopHandle() { }

	public static MateralPropertyLoopHandle Create(MaterialPropertyEffectEventConfig config) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public MaterialPropertyEffectEventConfig get_Config() { }

	[CompilerGenerated]
	private void set_Config(MaterialPropertyEffectEventConfig value) { }

	private void StartEffectInternal(EventContext eventContext, Nullable<Single> duration) { }

	public void StopExistingMaterialEffect() { }

	private override void Uncapped.IEventHandle.EndAndRelease(EventContext eventContext) { }

	private override bool Uncapped.IEventHandle.IsDone(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.LateUpdate(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.OwnerTransfer(EventContext newOwnerContext) { }

	private override bool Uncapped.IEventHandle.RepresentativeOnly() { }

	private override void Uncapped.IEventHandle.Start(EventContext eventContext) { }

	private override void Uncapped.IEventHandle.UpdateInterrupted(EventContext eventContext) { }

}

