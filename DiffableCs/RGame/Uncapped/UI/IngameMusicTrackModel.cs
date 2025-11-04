namespace Uncapped.UI;

public class IngameMusicTrackModel
{
	[CompilerGenerated]
	private readonly LocalizedString <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IntKey<FactionType> <Faction>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly AudioContainer <PreviewAudioContainer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly AudioContainer <MusicAudioContainer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsSelected>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsDefaultSelected>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private readonly float <Length>k__BackingField; //Field offset: 0x34

	public IntKey<FactionType> Faction
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsDefaultSelected
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsSelected
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float Length
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public AudioContainer MusicAudioContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AudioContainer PreviewAudioContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IngameMusicTrackModel(IngameMusicTrackElement musicTrackElement, bool isSelected) { }

	private float CalculateSoundCollectionLength(AudioContainer music) { }

	[CompilerGenerated]
	public IntKey<FactionType> get_Faction() { }

	[CompilerGenerated]
	public bool get_IsDefaultSelected() { }

	[CompilerGenerated]
	public bool get_IsSelected() { }

	[CompilerGenerated]
	public float get_Length() { }

	[CompilerGenerated]
	public AudioContainer get_MusicAudioContainer() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public AudioContainer get_PreviewAudioContainer() { }

}

