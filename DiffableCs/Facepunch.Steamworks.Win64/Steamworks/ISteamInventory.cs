namespace Steamworks;

internal class ISteamInventory : SteamInterface
{

	private static bool _AddPromoItem(IntPtr self, ref SteamInventoryResult_t pResultHandle, InventoryDefId itemDef) { }

	private static bool _AddPromoItems(IntPtr self, ref SteamInventoryResult_t pResultHandle, out InventoryDefId[] pArrayItemDefs, uint unArrayLength) { }

	private static bool _CheckResultSteamID(IntPtr self, SteamInventoryResult_t resultHandle, SteamId steamIDExpected) { }

	private static bool _ConsumeItem(IntPtr self, ref SteamInventoryResult_t pResultHandle, InventoryItemId itemConsume, uint unQuantity) { }

	private static bool _DeserializeResult(IntPtr self, ref SteamInventoryResult_t pOutResultHandle, IntPtr pBuffer, uint unBufferSize, bool bRESERVED_MUST_BE_FALSE) { }

	private static void _DestroyResult(IntPtr self, SteamInventoryResult_t resultHandle) { }

	private static bool _ExchangeItems(IntPtr self, ref SteamInventoryResult_t pResultHandle, out InventoryDefId[] pArrayGenerate, out UInt32[] punArrayGenerateQuantity, uint unArrayGenerateLength, out InventoryItemId[] pArrayDestroy, out UInt32[] punArrayDestroyQuantity, uint unArrayDestroyLength) { }

	private static bool _GenerateItems(IntPtr self, ref SteamInventoryResult_t pResultHandle, out InventoryDefId[] pArrayItemDefs, out UInt32[] punArrayQuantity, uint unArrayLength) { }

	private static bool _GetAllItems(IntPtr self, ref SteamInventoryResult_t pResultHandle) { }

	private static bool _GetEligiblePromoItemDefinitionIDs(IntPtr self, SteamId steamID, out InventoryDefId[] pItemDefIDs, ref uint punItemDefIDsArraySize) { }

	private static bool _GetItemDefinitionIDs(IntPtr self, out InventoryDefId[] pItemDefIDs, ref uint punItemDefIDsArraySize) { }

	private static bool _GetItemDefinitionProperty(IntPtr self, InventoryDefId iDefinition, string pchPropertyName, IntPtr pchValueBuffer, ref uint punValueBufferSizeOut) { }

	private static bool _GetItemPrice(IntPtr self, InventoryDefId iDefinition, ref ulong pCurrentPrice, ref ulong pBasePrice) { }

	private static bool _GetItemsByID(IntPtr self, ref SteamInventoryResult_t pResultHandle, ref InventoryItemId pInstanceIDs, uint unCountInstanceIDs) { }

	private static bool _GetItemsWithPrices(IntPtr self, out InventoryDefId[] pArrayItemDefs, out UInt64[] pCurrentPrices, out UInt64[] pBasePrices, uint unArrayLength) { }

	private static uint _GetNumItemsWithPrices(IntPtr self) { }

	private static bool _GetResultItemProperty(IntPtr self, SteamInventoryResult_t resultHandle, uint unItemIndex, string pchPropertyName, IntPtr pchValueBuffer, ref uint punValueBufferSizeOut) { }

	private static bool _GetResultItems(IntPtr self, SteamInventoryResult_t resultHandle, out SteamItemDetails_t[] pOutItemsArray, ref uint punOutItemsArraySize) { }

	private static Result _GetResultStatus(IntPtr self, SteamInventoryResult_t resultHandle) { }

	private static uint _GetResultTimestamp(IntPtr self, SteamInventoryResult_t resultHandle) { }

	private static bool _GrantPromoItems(IntPtr self, ref SteamInventoryResult_t pResultHandle) { }

	private static bool _InspectItem(IntPtr self, ref SteamInventoryResult_t pResultHandle, string pchItemToken) { }

	private static bool _LoadItemDefinitions(IntPtr self) { }

	private static bool _RemoveProperty(IntPtr self, SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName) { }

	private static SteamAPICall_t _RequestEligiblePromoItemDefinitionsIDs(IntPtr self, SteamId steamID) { }

	private static SteamAPICall_t _RequestPrices(IntPtr self) { }

	private static void _SendItemDropHeartbeat(IntPtr self) { }

	private static bool _SerializeResult(IntPtr self, SteamInventoryResult_t resultHandle, IntPtr pOutBuffer, ref uint punOutBufferSize) { }

	private static bool _SetProperty(IntPtr self, SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName, long nValue) { }

	private static bool _SetProperty(IntPtr self, SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName, string pchPropertyValue) { }

	private static bool _SetProperty(IntPtr self, SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName, float flValue) { }

	private static bool _SetProperty(IntPtr self, SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName, bool bValue) { }

	private static SteamAPICall_t _StartPurchase(IntPtr self, out InventoryDefId[] pArrayItemDefs, out UInt32[] punArrayQuantity, uint unArrayLength) { }

	private static SteamInventoryUpdateHandle_t _StartUpdateProperties(IntPtr self) { }

	private static bool _SubmitUpdateProperties(IntPtr self, SteamInventoryUpdateHandle_t handle, ref SteamInventoryResult_t pResultHandle) { }

	private static bool _TradeItems(IntPtr self, ref SteamInventoryResult_t pResultHandle, SteamId steamIDTradePartner, out InventoryItemId[] pArrayGive, out UInt32[] pArrayGiveQuantity, uint nArrayGiveLength, out InventoryItemId[] pArrayGet, out UInt32[] pArrayGetQuantity, uint nArrayGetLength) { }

	private static bool _TransferItemQuantity(IntPtr self, ref SteamInventoryResult_t pResultHandle, InventoryItemId itemIdSource, uint unQuantity, InventoryItemId itemIdDest) { }

	private static bool _TriggerItemDrop(IntPtr self, ref SteamInventoryResult_t pResultHandle, InventoryDefId dropListDefinition) { }

	internal ISteamInventory(bool IsGameServer) { }

	internal bool AddPromoItem(ref SteamInventoryResult_t pResultHandle, InventoryDefId itemDef) { }

	internal bool AddPromoItems(ref SteamInventoryResult_t pResultHandle, out InventoryDefId[] pArrayItemDefs, uint unArrayLength) { }

	internal bool CheckResultSteamID(SteamInventoryResult_t resultHandle, SteamId steamIDExpected) { }

	internal bool ConsumeItem(ref SteamInventoryResult_t pResultHandle, InventoryItemId itemConsume, uint unQuantity) { }

	internal bool DeserializeResult(ref SteamInventoryResult_t pOutResultHandle, IntPtr pBuffer, uint unBufferSize, bool bRESERVED_MUST_BE_FALSE) { }

	internal void DestroyResult(SteamInventoryResult_t resultHandle) { }

	internal bool ExchangeItems(ref SteamInventoryResult_t pResultHandle, out InventoryDefId[] pArrayGenerate, out UInt32[] punArrayGenerateQuantity, uint unArrayGenerateLength, out InventoryItemId[] pArrayDestroy, out UInt32[] punArrayDestroyQuantity, uint unArrayDestroyLength) { }

	internal bool GenerateItems(ref SteamInventoryResult_t pResultHandle, out InventoryDefId[] pArrayItemDefs, out UInt32[] punArrayQuantity, uint unArrayLength) { }

	internal bool GetAllItems(ref SteamInventoryResult_t pResultHandle) { }

	internal bool GetEligiblePromoItemDefinitionIDs(SteamId steamID, out InventoryDefId[] pItemDefIDs, ref uint punItemDefIDsArraySize) { }

	internal bool GetItemDefinitionIDs(out InventoryDefId[] pItemDefIDs, ref uint punItemDefIDsArraySize) { }

	internal bool GetItemDefinitionProperty(InventoryDefId iDefinition, string pchPropertyName, out string pchValueBuffer, ref uint punValueBufferSizeOut) { }

	internal bool GetItemPrice(InventoryDefId iDefinition, ref ulong pCurrentPrice, ref ulong pBasePrice) { }

	internal bool GetItemsByID(ref SteamInventoryResult_t pResultHandle, ref InventoryItemId pInstanceIDs, uint unCountInstanceIDs) { }

	internal bool GetItemsWithPrices(out InventoryDefId[] pArrayItemDefs, out UInt64[] pCurrentPrices, out UInt64[] pBasePrices, uint unArrayLength) { }

	internal uint GetNumItemsWithPrices() { }

	internal bool GetResultItemProperty(SteamInventoryResult_t resultHandle, uint unItemIndex, string pchPropertyName, out string pchValueBuffer, ref uint punValueBufferSizeOut) { }

	internal bool GetResultItems(SteamInventoryResult_t resultHandle, out SteamItemDetails_t[] pOutItemsArray, ref uint punOutItemsArraySize) { }

	internal Result GetResultStatus(SteamInventoryResult_t resultHandle) { }

	internal uint GetResultTimestamp(SteamInventoryResult_t resultHandle) { }

	public virtual IntPtr GetServerInterfacePointer() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool GrantPromoItems(ref SteamInventoryResult_t pResultHandle) { }

	internal bool InspectItem(ref SteamInventoryResult_t pResultHandle, string pchItemToken) { }

	internal bool LoadItemDefinitions() { }

	internal bool RemoveProperty(SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName) { }

	internal CallResult<SteamInventoryEligiblePromoItemDefIDs_t> RequestEligiblePromoItemDefinitionsIDs(SteamId steamID) { }

	internal CallResult<SteamInventoryRequestPricesResult_t> RequestPrices() { }

	internal void SendItemDropHeartbeat() { }

	internal bool SerializeResult(SteamInventoryResult_t resultHandle, IntPtr pOutBuffer, ref uint punOutBufferSize) { }

	internal bool SetProperty(SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName, float flValue) { }

	internal bool SetProperty(SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName, long nValue) { }

	internal bool SetProperty(SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName, string pchPropertyValue) { }

	internal bool SetProperty(SteamInventoryUpdateHandle_t handle, InventoryItemId nItemID, string pchPropertyName, bool bValue) { }

	internal CallResult<SteamInventoryStartPurchaseResult_t> StartPurchase(out InventoryDefId[] pArrayItemDefs, out UInt32[] punArrayQuantity, uint unArrayLength) { }

	internal SteamInventoryUpdateHandle_t StartUpdateProperties() { }

	internal static IntPtr SteamAPI_SteamGameServerInventory_v003() { }

	internal static IntPtr SteamAPI_SteamInventory_v003() { }

	internal bool SubmitUpdateProperties(SteamInventoryUpdateHandle_t handle, ref SteamInventoryResult_t pResultHandle) { }

	internal bool TradeItems(ref SteamInventoryResult_t pResultHandle, SteamId steamIDTradePartner, out InventoryItemId[] pArrayGive, out UInt32[] pArrayGiveQuantity, uint nArrayGiveLength, out InventoryItemId[] pArrayGet, out UInt32[] pArrayGetQuantity, uint nArrayGetLength) { }

	internal bool TransferItemQuantity(ref SteamInventoryResult_t pResultHandle, InventoryItemId itemIdSource, uint unQuantity, InventoryItemId itemIdDest) { }

	internal bool TriggerItemDrop(ref SteamInventoryResult_t pResultHandle, InventoryDefId dropListDefinition) { }

}

