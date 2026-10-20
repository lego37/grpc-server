namespace Uncapped;

public class UITweenRunner
{
	private Tween _tweenHandle; //Field offset: 0x10
	private IUITween _activeTween; //Field offset: 0x18
	private int _tweenHandleGen; //Field offset: 0x20
	private Action _cleanAction; //Field offset: 0x28
	protected IMonoEventProvider _activeEventProvider; //Field offset: 0x30

	public UITweenRunner() { }

	public void Clean() { }

	private void CleanActiveEventProvider() { }

	private void EnsureCachedCleanAction() { }

	public bool IsHandleActive(int handleId) { }

	public bool IsHandleOwner(int handleId) { }

	public void RequestBackward(ref int handleId) { }

	public void RequestStop(ref int handleId) { }

	public bool RequestTween(IUITween tweenData, IMonoEventProvider ownerMonoEvent, ref int handle) { }

	private void TweenComplete() { }

}

