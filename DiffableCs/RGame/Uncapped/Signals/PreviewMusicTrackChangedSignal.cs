namespace Uncapped.Signals;

[IsReadOnly]
public struct PreviewMusicTrackChangedSignal
{
	[CompilerGenerated]
	private readonly IngameMusicTrackVM <PreviewItem>k__BackingField; //Field offset: 0x0

	public IngameMusicTrackVM PreviewItem
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PreviewMusicTrackChangedSignal(IngameMusicTrackVM item) { }

	[CompilerGenerated]
	public IngameMusicTrackVM get_PreviewItem() { }

}

