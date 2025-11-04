namespace Uncapped;

[CreateAssetMenu(fileName = "FTUEAnnouncer", menuName = "Scriptable Objects/Sound/Announcers/FTUEAnnouncer", order = 1)]
public class FTUEAnnouncer : Announcer
{
	public FTUEAnnouncerAudioPair[] FTUEEventToAnnouncerVoiceOver; //Field offset: 0x18

	public FTUEAnnouncer() { }

}

