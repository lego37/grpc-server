namespace Uncapped.Signals;

[IsReadOnly]
public struct PlayerMusicSelectionChangedSignal
{
	[CompilerGenerated]
	private readonly IngameMusicTrackVM <SelectionItem>k__BackingField; //Field offset: 0x0

	public IngameMusicTrackVM SelectionItem
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PlayerMusicSelectionChangedSignal(IngameMusicTrackVM item) { }

	[CompilerGenerated]
	public IngameMusicTrackVM get_SelectionItem() { }

}

