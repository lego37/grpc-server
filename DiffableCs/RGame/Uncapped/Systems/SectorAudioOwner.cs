namespace Uncapped.Systems;

public class SectorAudioOwner : ITransformProvider, IEventRequirementMonitor, IEventOwner, IMultipleTransformsProvider
{
	public AudioOwner AudioOwner; //Field offset: 0x10
	public PoolObject<GameObject> RootRef; //Field offset: 0x18
	private Id _eventOwnerId; //Field offset: 0x28
	public LargeGroupAudioElement AudioElement; //Field offset: 0x30
	private EventHandleManager _eventHandleManager; //Field offset: 0x38
	private IDisposable _selfDisposeRef; //Field offset: 0x40
	private bool _playing; //Field offset: 0x48

	private override AimingRotationComponent Uncapped.IEventOwner.AimingRotationComponent
	{
		private get { } //Length: 62
	}

	private override IEventOwnerAnimationComponent[] Uncapped.IEventOwner.AnimationComponents
	{
		private get { } //Length: 62
	}

	private override IntKey<CosmeticItem> Uncapped.IEventOwner.ArmyColorsKey
	{
		private get { } //Length: 62
	}

	private override uint Uncapped.IEventOwner.ArmyId
	{
		private get { } //Length: 62
	}

	private override AudioOwner Uncapped.IEventOwner.AudioOwner
	{
		private get { } //Length: 5
	}

	private override EntityComponentBuffers Uncapped.IEventOwner.ComponentData
	{
		private get { } //Length: 62
	}

	private override Id Uncapped.IEventOwner.EventOwnerId
	{
		private get { } //Length: 4
		private set { } //Length: 4
	}

	private override Color Uncapped.IEventOwner.HealthbarArmyColor
	{
		private get { } //Length: 62
	}

	private override bool Uncapped.IEventOwner.IsControlledBySim
	{
		private get { } //Length: 3
	}

	private override Vector3 Uncapped.IEventOwner.LastHitDirection
	{
		private get { } //Length: 62
	}

	private override IReadOnlyList<MaterialPropertyEffectComponent> Uncapped.IEventOwner.MaterialPropertyEffectComponent
	{
		private get { } //Length: 62
	}

	private override Vector3 Uncapped.IEventOwner.MovementDirection
	{
		private get { } //Length: 62
	}

	private override PlayableDirector Uncapped.IEventOwner.PlayableDirector
	{
		private get { } //Length: 62
	}

	private override PresentationEventReceiver Uncapped.IEventOwner.PresentationEventReceiver
	{
		private get { } //Length: 62
	}

	private override uint Uncapped.IEventOwner.SimEntityId
	{
		private get { } //Length: 62
	}

	private override Transform Uncapped.IEventOwner.Transform
	{
		private get { } //Length: 310
	}

	private override IEventRequirement Uncapped.IEventRequirementMonitor.Requirement
	{
		private get { } //Length: 62
	}

	public SectorAudioOwner() { }

	public void FadeToVolume(float from, float targetVolume) { }

	public void ProcessUpdate(IPresentationTime presentationTime, SectorAudioData dataPoint, float vol) { }

	public bool ReadyForRelease() { }

	public void Release() { }

	public void Start(IDisposable selfDispost, PoolObject<GameObject> rootRef, EventHandleManager eventHandleManager, IGameDependenciesProvider deps, LargeGroupAudioElement audioelement) { }

	public void Stop() { }

	private override AimingRotationComponent Uncapped.IEventOwner.get_AimingRotationComponent() { }

	private override IEventOwnerAnimationComponent[] Uncapped.IEventOwner.get_AnimationComponents() { }

	private override IntKey<CosmeticItem> Uncapped.IEventOwner.get_ArmyColorsKey() { }

	private override uint Uncapped.IEventOwner.get_ArmyId() { }

	private override AudioOwner Uncapped.IEventOwner.get_AudioOwner() { }

	private override EntityComponentBuffers Uncapped.IEventOwner.get_ComponentData() { }

	private override Id Uncapped.IEventOwner.get_EventOwnerId() { }

	private override Color Uncapped.IEventOwner.get_HealthbarArmyColor() { }

	private override bool Uncapped.IEventOwner.get_IsControlledBySim() { }

	private override Vector3 Uncapped.IEventOwner.get_LastHitDirection() { }

	private override IReadOnlyList<MaterialPropertyEffectComponent> Uncapped.IEventOwner.get_MaterialPropertyEffectComponent() { }

	private override Vector3 Uncapped.IEventOwner.get_MovementDirection() { }

	private override PlayableDirector Uncapped.IEventOwner.get_PlayableDirector() { }

	private override PresentationEventReceiver Uncapped.IEventOwner.get_PresentationEventReceiver() { }

	private override uint Uncapped.IEventOwner.get_SimEntityId() { }

	private override Transform Uncapped.IEventOwner.get_Transform() { }

	private override void Uncapped.IEventOwner.HandleLabelChange() { }

	private override int Uncapped.IEventOwner.OwnerPlayVFX(VisualEffectManager visualEffectManager, VisualEffect vfx, Vector3 position, Quaternion rotation, Transform attachToParent, CosmeticArmyColors armyColors, bool worldPositionStays) { }

	private override void Uncapped.IEventOwner.set_EventOwnerId(Id value) { }

	private override void Uncapped.IEventOwner.TriggerTimelineEvent(IntKey<PresentationLabel> presentationLabel) { }

	private override IEventRequirement Uncapped.IEventRequirementMonitor.get_Requirement() { }

	private override bool Uncapped.IEventRequirementMonitor.IsRepresentativeRequirement(EventContext eventcontext) { }

	private override bool Uncapped.IEventRequirementMonitor.MeetRequirement(EventContext eventcontext) { }

	private override List<Transform> Uncapped.IMultipleTransformsProvider.GetTransformsByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

	private override Transform Uncapped.ITransformProvider.GetTransformByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

}

