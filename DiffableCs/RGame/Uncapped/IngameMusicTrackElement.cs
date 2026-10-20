namespace Uncapped;

public class IngameMusicTrackElement : IntegerElement<IngameMusicTrackElement, IngameMusicTrackTable>, IComparable<IngameMusicTrackElement>
{
	public string Name; //Field offset: 0x18
	public AudioContainer MusicTrack; //Field offset: 0x20
	public AudioContainer PreviewMusicTrack; //Field offset: 0x28
	public IntKey<FactionType> MusicFaction; //Field offset: 0x30
	public LocalizedString MusicName; //Field offset: 0x38
	public bool IsMusicDefaultSelected; //Field offset: 0x40

	public IngameMusicTrackElement() { }

	public override int CompareTo(IngameMusicTrackElement other) { }

	public virtual string GetName() { }

}

