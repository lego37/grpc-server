namespace Uncapped.Systems;

public class TimelineSystem : ILateUpdateGameSystem, IGameplaySystem
{
	private struct ActiveTimeline
	{
		public Id EventOwnerId; //Field offset: 0x0
		public double InitialSpeed; //Field offset: 0x8

	}

	private const int MaxExpectedTimelines = 4; //Field offset: 0x0
	private List<ActiveTimeline> _activeTimelines; //Field offset: 0x10
	private EventHandleManager _eventHandleManager; //Field offset: 0x18
	private IPresentationTime _presentationTime; //Field offset: 0x20

	public TimelineSystem(IGameDependenciesProvider dependencies) { }

	private static bool IsValidTimelineForTimeScaling(PlayableDirector director) { }

	private void OnRegisterTimeline(RegisterTimelineSignal signal) { }

	private bool TrySyncTimelineSpeedToTimeScale(ActiveTimeline activeTimeline) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override void Uncapped.Systems.ILateUpdateGameSystem.LateUpdate() { }

}

