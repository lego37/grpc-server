namespace Uncapped;

public interface IEventOwner : IMultipleTransformsProvider, ITransformProvider
{

	public AimingRotationComponent AimingRotationComponent
	{
		 get { } //Length: 0
	}

	public IEventOwnerAnimationComponent[] AnimationComponents
	{
		 get { } //Length: 0
	}

	public IntKey<CosmeticItem> ArmyColorsKey
	{
		 get { } //Length: 0
	}

	public uint ArmyId
	{
		 get { } //Length: 0
	}

	public AudioOwner AudioOwner
	{
		 get { } //Length: 0
	}

	public EntityComponentBuffers ComponentData
	{
		 get { } //Length: 0
	}

	public EntityConfig EntityConfig
	{
		 get { } //Length: 3
	}

	public Id EventOwnerId
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Color HealthbarArmyColor
	{
		 get { } //Length: 0
	}

	public bool IsControlledBySim
	{
		 get { } //Length: 0
	}

	public Vector3 LastHitDirection
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<MaterialPropertyEffectComponent> MaterialPropertyEffectComponent
	{
		 get { } //Length: 0
	}

	public Vector3 MovementDirection
	{
		 get { } //Length: 0
	}

	public PlayableDirector PlayableDirector
	{
		 get { } //Length: 0
	}

	public PresentationEventReceiver PresentationEventReceiver
	{
		 get { } //Length: 0
	}

	public uint SimEntityId
	{
		 get { } //Length: 0
	}

	public Transform Transform
	{
		 get { } //Length: 0
	}

	public IntKey<UnitType> UnitType
	{
		 get { } //Length: 82
	}

	public AimingRotationComponent get_AimingRotationComponent() { }

	public IEventOwnerAnimationComponent[] get_AnimationComponents() { }

	public IntKey<CosmeticItem> get_ArmyColorsKey() { }

	public uint get_ArmyId() { }

	public AudioOwner get_AudioOwner() { }

	public EntityComponentBuffers get_ComponentData() { }

	public EntityConfig get_EntityConfig() { }

	public Id get_EventOwnerId() { }

	public Color get_HealthbarArmyColor() { }

	public bool get_IsControlledBySim() { }

	public Vector3 get_LastHitDirection() { }

	public IReadOnlyList<MaterialPropertyEffectComponent> get_MaterialPropertyEffectComponent() { }

	public Vector3 get_MovementDirection() { }

	public PlayableDirector get_PlayableDirector() { }

	public PresentationEventReceiver get_PresentationEventReceiver() { }

	public uint get_SimEntityId() { }

	public Transform get_Transform() { }

	public IntKey<UnitType> get_UnitType() { }

	public void HandleLabelChange() { }

	public int OwnerPlayVFX(VisualEffectManager visualEffectManager, VisualEffect vfx, Vector3 position, Quaternion rotation, Transform attachToParent, CosmeticArmyColors armyColors, bool worldPositionStays) { }

	public void set_EventOwnerId(Id value) { }

	public void TriggerTimelineEvent(IntKey<PresentationLabel> presentationLabel) { }

}

