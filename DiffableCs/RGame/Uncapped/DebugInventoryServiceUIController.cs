namespace Uncapped;

public class DebugInventoryServiceUIController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		public SteamGeneratorContext context; //Field offset: 0x10

		public <>c__DisplayClass53_0() { }

		internal int <OnRunGeneratorResponse>b__0(RuntimeGeneratorItem x, RuntimeGeneratorItem y) { }

	}

	[SerializeField]
	private Button _generateItems; //Field offset: 0x20
	[SerializeField]
	private Button _craftItem; //Field offset: 0x28
	[SerializeField]
	private Button _giveAll; //Field offset: 0x30
	[SerializeField]
	private Button _consumeItems; //Field offset: 0x38
	[SerializeField]
	private Button _consumeAll; //Field offset: 0x40
	[SerializeField]
	private Button _forceRefresh; //Field offset: 0x48
	[SerializeField]
	private Button _purchaseItems; //Field offset: 0x50
	[SerializeField]
	private Button _steamGenerate; //Field offset: 0x58
	[SerializeField]
	private Button _steamGenerateContinuation; //Field offset: 0x60
	[SerializeField]
	private Toggle _isSubscribed; //Field offset: 0x68
	[SerializeField]
	private Toggle _autoDuplicateProtection; //Field offset: 0x70
	[SerializeField]
	private Toggle _generateAutomatically; //Field offset: 0x78
	[SerializeField]
	private TMP_InputField _generateItemsInputField; //Field offset: 0x80
	[SerializeField]
	private TMP_InputField _consumeItemsInputField; //Field offset: 0x88
	[SerializeField]
	private TMP_InputField _generatorInputField; //Field offset: 0x90
	[SerializeField]
	private TMP_InputField _entitlementConfigFilterInputField; //Field offset: 0x98
	[SerializeField]
	private TMP_Dropdown _entitlementConfigSelectorDropdown; //Field offset: 0xA0
	[SerializeField]
	private TMP_Dropdown _currentItemsDropdown; //Field offset: 0xA8
	[SerializeField]
	private TMP_Dropdown _generatorDropdown; //Field offset: 0xB0
	[SerializeField]
	private ScrollRect _scrollRect; //Field offset: 0xB8
	private TMP_Text _scrollableTextArea; //Field offset: 0xC0
	private List<Int32> _entitlementConfigSelectorDropdownValueToItemDefId; //Field offset: 0xC8
	private List<UInt64> _currentItemsDropdownValueToItemId; //Field offset: 0xD0
	private List<Int32> _generatorDropdownValueToItemDefId; //Field offset: 0xD8
	private Selectable[] _disabledWhenInventoryOutOfDate; //Field offset: 0xE0
	private SteamGeneratorContext _steamGeneratorContext; //Field offset: 0xE8

	public DebugInventoryServiceUIController() { }

	private IntKey<Entitlement> GetSelectedEntitlement() { }

	private void LoadEntitlementConfigs() { }

	private void LoadGenerators() { }

	private void LoadSteamInventory() { }

	private void OnAutoDuplicateProtectionChanged(bool value) { }

	private void OnAutoDuplicateProtectionEnabledChanged(Variable var) { }

	private void OnConsumeAllClicked() { }

	private void OnConsumeItemsClicked() { }

	private void OnConsumeItemsInputFieldChanged(string text) { }

	private void OnCraftItemClicked() { }

	public void OnCraftItemsResponse(SteamCraftItemsResults result) { }

	protected void OnDestroy() { }

	public void OnDuplicatesToCurrencyResponse(SteamDuplicateToCurrencyResults result) { }

	private void OnEntitlementConfigFilterInputChanged(string filter) { }

	private void OnForceRefreshClicked() { }

	private void OnGenerateItemsClicked() { }

	private void OnGenerateItemsInputFieldChanged(string text) { }

	private void OnGeneratorInputValueChanged(string text) { }

	private void OnGiveAllClicked() { }

	private void OnPurchaseClicked() { }

	public void OnRunGeneratorResponse(SteamGeneratorContext context) { }

	private void OnSteamDefinitionsUpdated(SteamDefinitionsUpdatedSignal _) { }

	private void OnSteamGenerateClicked() { }

	private void OnSteamGenerateContinuationClicked() { }

	public void OnSteamInventoryUpdated(SteamInventoryUpdatedSignal _) { }

	private void OnUnlockAllUnitsChanged(bool value) { }

	private void OnUnlockAllUnitsChanged(Variable var) { }

	private void RunSteamGenerator() { }

	protected void Start() { }

	protected void Update() { }

}

