namespace Uncapped;

public abstract class AbstractEventOwnerComponent : MonoBehaviour, IEventOwner, IMultipleTransformsProvider, ITransformProvider
{
	private static readonly IInitializeHandler[] EmptyInitializeHandlers; //Field offset: 0x0
	protected EventRunner _eventRunner; //Field offset: 0x20
	protected AudioOwner _audioOwner; //Field offset: 0x28
	[CompilerGenerated]
	private Id <EventOwnerId>k__BackingField; //Field offset: 0x30
	protected IInitializeHandler[] _initializeHandlerComponents; //Field offset: 0x38
	protected IArmyColorsHandler[] _armyColorsHandlers; //Field offset: 0x40
	protected PlayableDirector _playableDirector; //Field offset: 0x48
	protected PresentationEventReceiver _presentationEventReceiver; //Field offset: 0x50
	[CompilerGenerated]
	private ColliderFilterComponent[] <ColliderFilterComponents>k__BackingField; //Field offset: 0x58
	protected Dictionary<IntKey`1<TransformLabel>, List`1<Transform>> _transformLookup; //Field offset: 0x60
	protected AimingRotationComponent _aimingRotationComponent; //Field offset: 0x68
	[CompilerGenerated]
	private IntKey<CosmeticItem> <ArmyColorsKey>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Color <HealthbarArmyColor>k__BackingField; //Field offset: 0x74

	public abstract IEventOwnerAnimationComponent[] AnimationComponents
	{
		 get { } //Length: 0
	}

	public private override IntKey<CosmeticItem> ArmyColorsKey
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public abstract uint ArmyId
	{
		 get { } //Length: 0
	}

	public private ColliderFilterComponent[] ColliderFilterComponents
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public abstract EntityComponentBuffers ComponentData
	{
		 get { } //Length: 0
	}

	public override Id EventOwnerId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override Color HealthbarArmyColor
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public abstract bool IsControlledBySim
	{
		 get { } //Length: 0
	}

	public override Vector3 LastHitDirection
	{
		 get { } //Length: 79
	}

	public abstract IReadOnlyList<MaterialPropertyEffectComponent> MaterialPropertyEffectComponent
	{
		 get { } //Length: 0
	}

	public override Vector3 MovementDirection
	{
		 get { } //Length: 79
	}

	public abstract uint SimEntityId
	{
		 get { } //Length: 0
	}

	private override AimingRotationComponent Uncapped.IEventOwner.AimingRotationComponent
	{
		private get { } //Length: 5
	}

	private override AudioOwner Uncapped.IEventOwner.AudioOwner
	{
		private get { } //Length: 5
	}

	private override PlayableDirector Uncapped.IEventOwner.PlayableDirector
	{
		private get { } //Length: 5
	}

	private override PresentationEventReceiver Uncapped.IEventOwner.PresentationEventReceiver
	{
		private get { } //Length: 5
	}

	private override Transform Uncapped.IEventOwner.Transform
	{
		private get { } //Length: 260
	}

	private static AbstractEventOwnerComponent() { }

	protected AbstractEventOwnerComponent() { }

	public override void BuildLocalDataCache() { }

	public abstract IEventOwnerAnimationComponent[] get_AnimationComponents() { }

	[CompilerGenerated]
	public override IntKey<CosmeticItem> get_ArmyColorsKey() { }

	public abstract uint get_ArmyId() { }

	[CompilerGenerated]
	public ColliderFilterComponent[] get_ColliderFilterComponents() { }

	public abstract EntityComponentBuffers get_ComponentData() { }

	[CompilerGenerated]
	public override Id get_EventOwnerId() { }

	[CompilerGenerated]
	public override Color get_HealthbarArmyColor() { }

	public abstract bool get_IsControlledBySim() { }

	public override Vector3 get_LastHitDirection() { }

	public abstract IReadOnlyList<MaterialPropertyEffectComponent> get_MaterialPropertyEffectComponent() { }

	public override Vector3 get_MovementDirection() { }

	public abstract uint get_SimEntityId() { }

	public abstract List<Transform> GetTransformsByLabel(IntKey<TransformLabel> transformLabel, bool required = true) { }

	public override void HandleLabelChange() { }

	private void OnPlayableDirectorStopped(PlayableDirector director) { }

	public override int OwnerPlayVFX(VisualEffectManager visualEffectManager, VisualEffect vfx, Vector3 position, Quaternion rotation, Transform attachToParent, CosmeticArmyColors armyColors, bool worldPositionStays) { }

	[CompilerGenerated]
	private void set_ArmyColorsKey(IntKey<CosmeticItem> value) { }

	[CompilerGenerated]
	private void set_ColliderFilterComponents(ColliderFilterComponent[] value) { }

	[CompilerGenerated]
	public override void set_EventOwnerId(Id value) { }

	[CompilerGenerated]
	protected void set_HealthbarArmyColor(Color value) { }

	public override void SetCosmeticArmyColors(IntKey<CosmeticItem> armyColors) { }

	public abstract void TriggerTimelineEvent(IntKey<PresentationLabel> presentationLabel) { }

	private override AimingRotationComponent Uncapped.IEventOwner.get_AimingRotationComponent() { }

	private override AudioOwner Uncapped.IEventOwner.get_AudioOwner() { }

	private override PlayableDirector Uncapped.IEventOwner.get_PlayableDirector() { }

	private override PresentationEventReceiver Uncapped.IEventOwner.get_PresentationEventReceiver() { }

	private override Transform Uncapped.IEventOwner.get_Transform() { }

	private override Transform Uncapped.ITransformProvider.GetTransformByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

}

