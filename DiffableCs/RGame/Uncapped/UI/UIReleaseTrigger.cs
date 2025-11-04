namespace Uncapped.UI;

public class UIReleaseTrigger : MonoBehaviour, IReleaseHandler
{
	public UnityEvent Release; //Field offset: 0x20

	public UIReleaseTrigger() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

