namespace Uncapped;

public class UITweenComponent : MonoBehaviour, IUITweenRunnerProvider
{
	private List<UITweenRunner> _runners; //Field offset: 0x20
	private int _internalHandle; //Field offset: 0x28

	public UITweenComponent() { }

	public override void Clean() { }

	protected void OnDisable() { }

	public void RequestBackward() { }

	public void RequestStop() { }

	public bool RequestTween(IUITween tweenData, IMonoEventProvider eventProvider) { }

	public override UITweenRunner Runner(int index) { }

}

