namespace Uncapped;

public struct FTUEAnnouncerAudioPair
{
	[Tooltip("The alert event to bind announcer audio for")]
	public IntKey<AlertEventRequirementElement> FTUEAnnoucerEvent; //Field offset: 0x0
	[Tooltip("The audio container for this announcer when event is triggered")]
	public AudioContainer AnnouncerVoiceOver; //Field offset: 0x8

}

