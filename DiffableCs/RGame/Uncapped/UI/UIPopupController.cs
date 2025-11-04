namespace Uncapped.UI;

public class UIPopupController : MonoBehaviour, IUIRoot
{
	[SerializeField]
	private ShowUIObject _simpleDialog; //Field offset: 0x20
	[SerializeField]
	private ShowUIObject _spinnerDialog; //Field offset: 0x28
	[SerializeField]
	private PopupTitleTable _popupTypeToTilteTable; //Field offset: 0x30
	[SerializeField]
	private PurchaseErrorStringTable _purchaseErrorStringTable; //Field offset: 0x38
	[SerializeField]
	private ServerErrorStringTable _serverErrorStringTable; //Field offset: 0x40
	private SignalRouter _signalRouter; //Field offset: 0x48
	private IUIObjectPool _uiPool; //Field offset: 0x50
	private UIObject _simpleDialogObject; //Field offset: 0x58
	private SpinnerDialogVM _spinnerDialogObject; //Field offset: 0x60

	private override Transform Uncapped.UI.IUIRoot.Root
	{
		private get { } //Length: 78
	}

	public UIPopupController() { }

	private LocalizedString GetTitle(PopupType type) { }

	private void HandleDismissSpinnerDialog(UIHideSpinnerDialogSignal _) { }

	private void HandleShowPurchaseErrorDialog(UIShowPurchaseErrorDialogSignal signal) { }

	private void HandleShowServerErrorDialog(UIShowServerErrorDialogSignal signal) { }

	private void HandleShowSimpleDialog(UIShowSimpleDialogSignal signal) { }

	private void HandleShowSpinnerDialog(UIShowSpinnerDialogSignal args) { }

	public void Init(IMenuDependenciesProvider menuDependencies) { }

	public void OnSimpleDialogRelease() { }

	private void ShowSimpleDialog(LocalizedString title, LocalizedString description) { }

	private override Transform Uncapped.UI.IUIRoot.get_Root() { }

}

