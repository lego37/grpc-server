namespace Uncapped;

public static class EventCheckUtil
{

	public static bool CheckCondition(IEnumerator<ICondition`1<T>> conditions, T value, LogicOperator logicOperator = 2, bool previousResult = false) { }

	public static bool CheckCurrentSimFrameLabelRequirement(Simulation simulation, PresentationComponentBuffers presentationBuffers, uint entityId, LabelFilter labelFilter, PresentationLabelFilter presentationLabelFilter) { }

	public static bool CheckLabelTriggerCondition(EventContext context, LabelFilter labelFilter, PresentationLabelFilter presentationLabelFilter) { }

	private static bool CheckPreviousSimFrameLabelTriggerRequirement(Simulation simulation, PresentationComponentBuffers presentationBuffers, uint entityId, LabelFilter labelFilter, PresentationLabelFilter presentationLabelFilter) { }

	public static bool CheckRanges(TComparison[] ranges, TPayload value) { }

	public static bool CompareEquality(EqualityOperator equalityOperator, T target, T value) { }

	public static bool CompareLogic(LogicOperator logicOperator, bool first, bool second) { }

	public static bool EvaluateRequirement(IEvaluateContextConditional[] conditions, EventContext context) { }

	public static bool IsValidEvent(UnitStateEvent regEvent) { }

	public static bool MeetCondition(Condition[] conditions, IEventOwner owner, IGameDependenciesProvider deps, IMenuDependenciesProvider menuDeps) { }

	public static bool MeetCondition(Condition[] conditions, IEventOwner owner, IGameDependenciesProvider deps) { }

	public static bool MeetCondition(Condition[] conditions, EventContext eventContext) { }

	private static bool PassesSimFrameLabels(UnitLabelCache unitLabelCache, PresentationLabelCache presentationLabelCache, IReadOnlyNativeSparseDataSet<CachedLabelSet`1<UnitLabelType>> unitLabelBuffer, IReadOnlyComponentBuffer<CachedLabelSet`1<PresentationLabelType>> presentationLabelBuffer, uint entityId, LabelFilter labelFilter, PresentationLabelFilter presentationLabelFilter) { }

}

