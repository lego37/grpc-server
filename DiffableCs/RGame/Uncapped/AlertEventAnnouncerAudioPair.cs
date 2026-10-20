namespace Uncapped;

public struct AlertEventAnnouncerAudioPair
{
	[Tooltip("The alert event to bind alert audio for")]
	public IntKey<AlertEvent> AlertEvent; //Field offset: 0x0
	[Tooltip("The audio container for this announcer when alert is triggered")]
	public AudioContainer AnnouncerAlertAudioContainer; //Field offset: 0x8

}

