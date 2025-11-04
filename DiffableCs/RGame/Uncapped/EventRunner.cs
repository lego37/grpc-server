namespace Uncapped;

public class EventRunner : IInjectEventOwner, IInjectGameDependencies
{
	[CompilerGenerated]
	private EventTriggerRequirementCache <EventCache>k__BackingField; //Field offset: 0x10
	private IEventOwner _owner; //Field offset: 0x18
	private IGameDependenciesProvider _dependencies; //Field offset: 0x20
	private List<UnitStateEvent> _alreadyTriggered; //Field offset: 0x28
	private int _lifetimeTriggeredCount; //Field offset: 0x30
	private bool _monitoredEventsRequireRefresh; //Field offset: 0x34

	internal EventTriggerRequirementCache EventCache
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public EventRunner() { }

	public void ClearTriggeredCache() { }

	internal EventContext CreateEventContext(bool requestActivelyMonitoredEventRefresh = false) { }

	internal void EnsureEventCacheIsSet() { }

	[CompilerGenerated]
	internal EventTriggerRequirementCache get_EventCache() { }

	public override void Inject(IEventOwner owner) { }

	public override void Inject(IGameDependenciesProvider deps) { }

	public void MarkMonitoredEventsAsRequiringRefresh() { }

	internal void ProcessEvents(List<UnitStateEvent> unitStateEvents, EventContext eventContext) { }

	public bool RegisterRequirementEvents(IntKey<EventCollection>[] tableEntries) { }

	public bool RegisterRequirementEvents(UnitStateEvent[] events) { }

	public void Release() { }

	[CompilerGenerated]
	internal void set_EventCache(EventTriggerRequirementCache value) { }

	public virtual string ToString() { }

	public void TriggerAnimationsForState(EntityState currentState) { }

	public void TriggerArmyColorChangedEvents() { }

	public void TriggerAssetCreationEvents() { }

	public void TriggerHitEvents(HitEventContextData hitEventData) { }

	public void TriggerInteractionEvents(InteractionType interaction) { }

	public void TriggerKillStreakEvents() { }

	public void TriggerLabelEvents(bool isInitialize) { }

	public void TriggerStateEvents(Nullable<EntityState> transitioningFrom, EntityState transitioningTo, bool isInitialize) { }

	public void TriggerTimelineSingleLabelEvent(CachedLabel<PresentationLabelType> presentationLabeOverride) { }

	public void TriggerTimelineSingleLabelEventWithContextData(CachedLabel<PresentationLabelType> presentationLabeOverride, IContextData contextData) { }

}

