namespace Steamworks;

internal class ISteamParties : SteamInterface
{

	private static void _CancelReservation(IntPtr self, PartyBeaconID_t ulBeacon, SteamId steamIDUser) { }

	private static SteamAPICall_t _ChangeNumOpenSlots(IntPtr self, PartyBeaconID_t ulBeacon, uint unOpenSlots) { }

	private static SteamAPICall_t _CreateBeacon(IntPtr self, uint unOpenSlots, ref SteamPartyBeaconLocation_t pBeaconLocation, string pchConnectString, string pchMetadata) { }

	private static bool _DestroyBeacon(IntPtr self, PartyBeaconID_t ulBeacon) { }

	private static bool _GetAvailableBeaconLocations(IntPtr self, ref SteamPartyBeaconLocation_t pLocationList, uint uMaxNumLocations) { }

	private static PartyBeaconID_t _GetBeaconByIndex(IntPtr self, uint unIndex) { }

	private static bool _GetBeaconDetails(IntPtr self, PartyBeaconID_t ulBeaconID, ref SteamId pSteamIDBeaconOwner, ref SteamPartyBeaconLocation_t pLocation, IntPtr pchMetadata, int cchMetadata) { }

	private static bool _GetBeaconLocationData(IntPtr self, SteamPartyBeaconLocation_t BeaconLocation, SteamPartyBeaconLocationData eData, IntPtr pchDataStringOut, int cchDataStringOut) { }

	private static uint _GetNumActiveBeacons(IntPtr self) { }

	private static bool _GetNumAvailableBeaconLocations(IntPtr self, ref uint puNumLocations) { }

	private static SteamAPICall_t _JoinParty(IntPtr self, PartyBeaconID_t ulBeaconID) { }

	private static void _OnReservationCompleted(IntPtr self, PartyBeaconID_t ulBeacon, SteamId steamIDUser) { }

	internal ISteamParties(bool IsGameServer) { }

	internal void CancelReservation(PartyBeaconID_t ulBeacon, SteamId steamIDUser) { }

	internal CallResult<ChangeNumOpenSlotsCallback_t> ChangeNumOpenSlots(PartyBeaconID_t ulBeacon, uint unOpenSlots) { }

	internal CallResult<CreateBeaconCallback_t> CreateBeacon(uint unOpenSlots, SteamPartyBeaconLocation_t pBeaconLocation, string pchConnectString, string pchMetadata) { }

	internal bool DestroyBeacon(PartyBeaconID_t ulBeacon) { }

	internal bool GetAvailableBeaconLocations(ref SteamPartyBeaconLocation_t pLocationList, uint uMaxNumLocations) { }

	internal PartyBeaconID_t GetBeaconByIndex(uint unIndex) { }

	internal bool GetBeaconDetails(PartyBeaconID_t ulBeaconID, ref SteamId pSteamIDBeaconOwner, ref SteamPartyBeaconLocation_t pLocation, out string pchMetadata) { }

	internal bool GetBeaconLocationData(SteamPartyBeaconLocation_t BeaconLocation, SteamPartyBeaconLocationData eData, out string pchDataStringOut) { }

	internal uint GetNumActiveBeacons() { }

	internal bool GetNumAvailableBeaconLocations(ref uint puNumLocations) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal CallResult<JoinPartyCallback_t> JoinParty(PartyBeaconID_t ulBeaconID) { }

	internal void OnReservationCompleted(PartyBeaconID_t ulBeacon, SteamId steamIDUser) { }

	internal static IntPtr SteamAPI_SteamParties_v002() { }

}

