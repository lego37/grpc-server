namespace Uncapped;

public class AnimationEventPostUpdater : Key, IUpdatable, IListItem
{
	private IGameDependenciesProvider _deps; //Field offset: 0x18
	private Id _eventOwnerId; //Field offset: 0x20
	private AnimationTimeLine[] _timelines; //Field offset: 0x28
	private AnimancerState _animancerState; //Field offset: 0x30
	private Int32[] _nextEventIndex; //Field offset: 0x38
	private Single[] _nextRevolution; //Field offset: 0x40

	public AnimationEventPostUpdater() { }

	private override void Animancer.IUpdatable.Update() { }

	public void Init(AnimancerState animancerState, IEventOwner owner, AnimationTimeLine[] timeline, IGameDependenciesProvider deps) { }

}

