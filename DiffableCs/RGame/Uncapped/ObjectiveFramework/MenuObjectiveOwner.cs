namespace Uncapped.ObjectiveFramework;

[Inspectable]
public class MenuObjectiveOwner : IEventOwner, IMultipleTransformsProvider, ITransformProvider, IObjectiveContextProvider
{
	private IGameDependenciesProvider _gameDeps; //Field offset: 0x10
	private IMenuDependenciesProvider _menuDeps; //Field offset: 0x18
	private UIMenuTutorialController _controller; //Field offset: 0x20
	private AudioOwner _audioOwner; //Field offset: 0x28
	private SignalRouter _signalRouter; //Field offset: 0x30
	private HashSet<GameObject> _dynamicGameObject; //Field offset: 0x38
	private HashSet<UIObject> _dynamicUIObject; //Field offset: 0x40
	private HashSet<ObjectiveMetaID> _completedObjectiveMeta; //Field offset: 0x48
	[CompilerGenerated]
	private Id <EventOwnerId>k__BackingField; //Field offset: 0x50
	private EventContext _eventContext; //Field offset: 0x58
	private UIFocusContextValues _focusInfo; //Field offset: 0x60
	private WorldFocusContextValue _worldFocusInfo; //Field offset: 0x68
	private UIFloatingKeyboardContextValue _floatingKeyboardInfo; //Field offset: 0x70
	private LocStringArgsContextValue _locStringArgsInfo; //Field offset: 0x78

	public AudioOwner AudioOwner
	{
		 get { } //Length: 5
	}

	public override Id EventOwnerId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IGameDependenciesProvider GameDependencies
	{
		 get { } //Length: 5
	}

	public IMenuDependenciesProvider MenuDependencies
	{
		 get { } //Length: 5
	}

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
		private get { } //Length: 110
	}

	private override AudioOwner Uncapped.IEventOwner.AudioOwner
	{
		private get { } //Length: 5
	}

	private override EntityComponentBuffers Uncapped.IEventOwner.ComponentData
	{
		private get { } //Length: 62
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
		private get { } //Length: 3
	}

	private override PresentationEventReceiver Uncapped.IEventOwner.PresentationEventReceiver
	{
		private get { } //Length: 62
	}

	private override uint Uncapped.IEventOwner.SimEntityId
	{
		private get { } //Length: 6
	}

	private override Transform Uncapped.IEventOwner.Transform
	{
		private get { } //Length: 3
	}

	private override LocStringArgsContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.LocStringArgsContext
	{
		private get { } //Length: 5
	}

	private override UIFloatingKeyboardContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.UIFloatingKeyboardContext
	{
		private get { } //Length: 5
	}

	private override UIFocusContextValues Uncapped.ObjectiveFramework.IObjectiveContextProvider.UIFocusContext
	{
		private get { } //Length: 5
	}

	private override WorldFocusContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.WorldFocusContext
	{
		private get { } //Length: 5
	}

	public MenuObjectiveOwner() { }

	public void CleanUp() { }

	public void DespawnAllObject() { }

	public void DespawnAllUIObject() { }

	public void DespawnObject(GameObject objToDestroy) { }

	public void DespawnUIObject(UIObject instance) { }

	public void EndTutorial() { }

	public AudioOwner get_AudioOwner() { }

	[CompilerGenerated]
	public override Id get_EventOwnerId() { }

	public IGameDependenciesProvider get_GameDependencies() { }

	public IMenuDependenciesProvider get_MenuDependencies() { }

	public void Init(IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps, UIMenuTutorialController controller) { }

	public void MarkMenuTutorialComplete(MainMenuTutorialFlags flag) { }

	[CompilerGenerated]
	public override void set_EventOwnerId(Id value) { }

	public void SetPlayerInputEnabled(bool enable) { }

	public GameObject SpawnObject(GameObject obj, Transform parent) { }

	public UIObject SpawnUIObject(ShowUIObject uiObject, Transform parent) { }

	public override void TriggerTimelineEvent(IntKey<PresentationLabel> presentationLabel) { }

	private override AimingRotationComponent Uncapped.IEventOwner.get_AimingRotationComponent() { }

	private override IEventOwnerAnimationComponent[] Uncapped.IEventOwner.get_AnimationComponents() { }

	private override IntKey<CosmeticItem> Uncapped.IEventOwner.get_ArmyColorsKey() { }

	private override uint Uncapped.IEventOwner.get_ArmyId() { }

	private override AudioOwner Uncapped.IEventOwner.get_AudioOwner() { }

	private override EntityComponentBuffers Uncapped.IEventOwner.get_ComponentData() { }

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

	private override List<Transform> Uncapped.IMultipleTransformsProvider.GetTransformsByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

	private override Transform Uncapped.ITransformProvider.GetTransformByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

	private override LocStringArgsContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.get_LocStringArgsContext() { }

	private override UIFloatingKeyboardContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.get_UIFloatingKeyboardContext() { }

	private override UIFocusContextValues Uncapped.ObjectiveFramework.IObjectiveContextProvider.get_UIFocusContext() { }

	private override WorldFocusContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.get_WorldFocusContext() { }

}

