namespace Uncapped.UI;

public class ShopMainScreenPreviewElementVM : ViewModel
{
	public EntitlementVM ItemVM; //Field offset: 0x50
	public Action<ShopPreviewElementClickedSignal> OnClick; //Field offset: 0x58

	public ShopMainScreenPreviewElementVM() { }

	public void SendItemPreviewClickedSignal() { }

}

