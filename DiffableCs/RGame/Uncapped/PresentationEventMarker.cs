namespace Uncapped;

public class PresentationEventMarker : Marker, INotification, INotificationOptionProvider
{
	public string Comment; //Field offset: 0x28
	public IntKey<PresentationLabel> Label; //Field offset: 0x30

	private override PropertyName UnityEngine.Playables.INotification.id
	{
		private get { } //Length: 3
	}

	private override NotificationFlags UnityEngine.Timeline.INotificationOptionProvider.flags
	{
		private get { } //Length: 6
	}

	public PresentationEventMarker() { }

	private override PropertyName UnityEngine.Playables.INotification.get_id() { }

	private override NotificationFlags UnityEngine.Timeline.INotificationOptionProvider.get_flags() { }

}

