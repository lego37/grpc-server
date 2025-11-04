namespace Uncapped;

public class PresentationEventReceiver : MonoBehaviour, INotificationReceiver, IInjectEventOwner
{
	private IEventOwner _eventOwner; //Field offset: 0x20

	public PresentationEventReceiver() { }

	public override void OnNotify(Playable origin, INotification notification, object context) { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

}

