namespace Uncapped;

[RequireComponent(typeof(MaterialPropertyEffectComponent))]
public class EventOwnerComponent : AbstractEventOwnerComponent, IEventOwnerComponent, IReleaseHandler, ITimePresenter
{
	private ClientGlobalConfigDefinition _clientGlobalConfigDefinition; //Field offset: 0x88
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x90
	public UnitStateEvent[] Events; //Field offset: 0x98
	public IntKey<EventCollection>[] EventCollections; //Field offset: 0xA0
	private MaterialPropertyEffectComponent _materialPropertyEffectComponent; //Field offset: 0xA8
	private EventOwnerAnimationComponent[] _animationComponents; //Field offset: 0xB0
	private uint _armyId; //Field offset: 0xB8
	private IGameDependenciesProvider _dependencies; //Field offset: 0xC0
	private IReadOnlyList<MaterialPropertyEffectComponent> _materials; //Field offset: 0xC8
	private IInjectGameDependencies[] _injectDependenciesHandlers; //Field offset: 0xD0
	private IInjectEventOwner[] _injectOwnerHandlers; //Field offset: 0xD8
	private VisualEffect[] _childVisualEffects; //Field offset: 0xE0
	private OneOffAnimation[] _childOneOffAnimations; //Field offset: 0xE8
	private SoloAnimation[] _childSoloAnimations; //Field offset: 0xF0
	protected IEventOwner _parentSimEntity; //Field offset: 0xF8

	public virtual IEventOwnerAnimationComponent[] AnimationComponents
	{
		 get { } //Length: 8
	}

	public virtual uint ArmyId
	{
		 get { } //Length: 7
	}

	public virtual EntityComponentBuffers ComponentData
	{
		 get { } //Length: 72
	}

	public EventRunner EventRunner
	{
		 get { } //Length: 5
	}

	public virtual bool IsControlledBySim
	{
		 get { } //Length: 84
	}

	public virtual IReadOnlyList<MaterialPropertyEffectComponent> MaterialPropertyEffectComponent
	{
		 get { } //Length: 8
	}

	public virtual uint SimEntityId
	{
		 get { } //Length: 87
	}

	public EventOwnerComponent() { }

	public virtual void BuildLocalDataCache() { }

	public virtual IEventOwnerAnimationComponent[] get_AnimationComponents() { }

	public virtual uint get_ArmyId() { }

	public virtual EntityComponentBuffers get_ComponentData() { }

	public EventRunner get_EventRunner() { }

	public virtual bool get_IsControlledBySim() { }

	public virtual IReadOnlyList<MaterialPropertyEffectComponent> get_MaterialPropertyEffectComponent() { }

	public virtual uint get_SimEntityId() { }

	public virtual List<Transform> GetTransformsByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

	public void Init(IEventOwner parentOwner, IGameDependenciesProvider deps) { }

	public void InitWithoutRegistration(IGameDependenciesProvider deps) { }

	public override void InjectDependencies(IGameDependenciesProvider deps) { }

	public override void InjectOwner() { }

	public void RegisterEvents() { }

	public void SetArmyId(uint armyId) { }

	public virtual void TriggerTimelineEvent(IntKey<PresentationLabel> presentationLabel) { }

	private override void Uncapped.ITimePresenter.SetTimeScale(float timeScale) { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	public void UpdatePerspectiveArmyColors() { }

}

