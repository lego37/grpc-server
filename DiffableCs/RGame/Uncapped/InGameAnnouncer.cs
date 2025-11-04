namespace Uncapped;

[CreateAssetMenu(fileName = "InGameAnnouncer", menuName = "Scriptable Objects/Sound/Announcers/InGameAnnouncer", order = 1)]
public class InGameAnnouncer : Announcer
{
	public AssetReference FTUEAnnouncer; //Field offset: 0x18
	public AlertEventAnnouncerAudioPair[] AlertEventToAnnouncerAudios; //Field offset: 0x20

	public InGameAnnouncer() { }

}

