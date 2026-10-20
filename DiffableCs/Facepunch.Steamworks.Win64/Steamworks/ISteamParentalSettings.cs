namespace Steamworks;

internal class ISteamParentalSettings : SteamInterface
{

	private static bool _BIsAppBlocked(IntPtr self, AppId nAppID) { }

	private static bool _BIsAppInBlockList(IntPtr self, AppId nAppID) { }

	private static bool _BIsFeatureBlocked(IntPtr self, ParentalFeature eFeature) { }

	private static bool _BIsFeatureInBlockList(IntPtr self, ParentalFeature eFeature) { }

	private static bool _BIsParentalLockEnabled(IntPtr self) { }

	private static bool _BIsParentalLockLocked(IntPtr self) { }

	internal ISteamParentalSettings(bool IsGameServer) { }

	internal bool BIsAppBlocked(AppId nAppID) { }

	internal bool BIsAppInBlockList(AppId nAppID) { }

	internal bool BIsFeatureBlocked(ParentalFeature eFeature) { }

	internal bool BIsFeatureInBlockList(ParentalFeature eFeature) { }

	internal bool BIsParentalLockEnabled() { }

	internal bool BIsParentalLockLocked() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal static IntPtr SteamAPI_SteamParentalSettings_v001() { }

}

