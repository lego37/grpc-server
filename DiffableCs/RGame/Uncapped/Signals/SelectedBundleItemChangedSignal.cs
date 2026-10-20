namespace Uncapped.Signals;

[IsReadOnly]
public struct SelectedBundleItemChangedSignal
{
	[CompilerGenerated]
	private readonly BundleItemPreviewModel <SelectedModel>k__BackingField; //Field offset: 0x0

	public BundleItemPreviewModel SelectedModel
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SelectedBundleItemChangedSignal(BundleItemPreviewModel model) { }

	[CompilerGenerated]
	public BundleItemPreviewModel get_SelectedModel() { }

}

