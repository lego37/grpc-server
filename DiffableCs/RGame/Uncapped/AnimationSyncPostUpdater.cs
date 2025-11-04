namespace Uncapped;

public class AnimationSyncPostUpdater : Key, IUpdatable, IListItem
{
	private Id _eventOwnerId; //Field offset: 0x18
	private AnimancerState _animancerState; //Field offset: 0x20
	private NativeArray<Single> _animationBuffer; //Field offset: 0x28
	private IAnimationSyncControl _syncTarget; //Field offset: 0x38
	private EventHandleManager _eventHandleManager; //Field offset: 0x40

	public AnimationSyncPostUpdater() { }

	private override void Animancer.IUpdatable.Update() { }

	public void Init(AnimancerState animancerState, IEventOwner owner, IAnimationSyncControl syncTarget, NativeArray<Single> animationBuffer, IGameDependenciesProvider deps) { }

}

