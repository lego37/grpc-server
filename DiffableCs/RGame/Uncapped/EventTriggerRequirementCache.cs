namespace Uncapped;

internal class EventTriggerRequirementCache
{
	[CompilerGenerated]
	private struct <>c__DisplayClass22_0
	{
		public EventRunner eventRunner; //Field offset: 0x0
		public EventContext eventContext; //Field offset: 0x8

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass24_0
	{
		public EventRunner eventRunner; //Field offset: 0x0

	}

	public static readonly EventTriggerRequirementCache Empty; //Field offset: 0x0
	private const int MaxEntityStateEvents = 32; //Field offset: 0x0
	private const int MaxEntityStateTransitionEvents = 4; //Field offset: 0x0
	private static readonly List<UnitStateEvent> EmptyEventList; //Field offset: 0x8
	private static readonly EntityState MaxEntityState; //Field offset: 0x10
	private static readonly byte StateTransitionBitShift; //Field offset: 0x14
	private List<UnitStateEvent> _noRequirementEvents; //Field offset: 0x10
	private List<UnitStateEvent> _labelEvents; //Field offset: 0x18
	private List<UnitStateEvent> _hitEvents; //Field offset: 0x20
	private List<UnitStateEvent> _assetCreationEvents; //Field offset: 0x28
	private List<UnitStateEvent> _armyColorChangedEvents; //Field offset: 0x30
	private List<UnitStateEvent> _interactionEvents; //Field offset: 0x38
	private List<UnitStateEvent> _streakEvents; //Field offset: 0x40
	internal SparseDataSet<List`1<UnitStateEvent>> _eventsByEntityState; //Field offset: 0x48
	internal SparseDataSet<List`1<UnitStateEvent>> _eventsByEntityStateTransitions; //Field offset: 0x50
	private bool _immutable; //Field offset: 0x58

	private static EventTriggerRequirementCache() { }

	public EventTriggerRequirementCache() { }

	[CompilerGenerated]
	internal static bool <TriggerAnimationsForState>g__TriggerAnimationEventData|24_0(List<UnitStateEvent> unitStateEvents, ref <>c__DisplayClass24_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static void <TriggerStateEvents>g__Trigger|22_0(List<UnitStateEvent> unitStateEvents, ref <>c__DisplayClass22_0 unnamed_param_1) { }

	private void BucketRequirementSet(UnitStateEvent regEvent, IEventRequirement eventRequirement) { }

	public void MarkAsImmutable() { }

	public bool RegisterRequirementEvents(UnitStateEvent[] events, IEventOwner owner) { }

	public bool RegisterRequirementEvents(List<UnitStateEvent> events, IEventOwner owner) { }

	private static uint ToEntityStateSparseSetId(EntityState state) { }

	private static uint ToEntityStateSparseSetId(EntityState from, EntityState to) { }

	public virtual string ToString() { }

	public void TriggerAnimationsForState(EventRunner eventRunner, EntityState transitioningTo) { }

	public void TriggerArmyColorChangedEvents(EventRunner eventRunner) { }

	public void TriggerAssetCreationEvents(EventRunner eventRunner) { }

	public void TriggerHitEvents(EventRunner eventRunner, HitEventContextData hitEventData) { }

	public void TriggerInteractionEvents(EventRunner eventRunner, InteractionType interaction) { }

	public void TriggerKillStreakEvents(EventRunner eventRunner) { }

	public void TriggerLabelEvents(EventRunner eventRunner, EntityState entityState, EventContext context) { }

	public void TriggerStateEvents(EventRunner eventRunner, Nullable<EntityState> transitioningFrom, EntityState transitioningTo, EventContext eventContext) { }

}

