namespace Uncapped;

public class UncappedSteamFriends
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__20_0(FriendModel x, FriendModel y) { }

	}

	private const string SteamFriendAdd = "friendadd"; //Field offset: 0x0
	private static Comparison<FriendModel> FriendModelComparison; //Field offset: 0x0
	[CompilerGenerated]
	private Action <FriendsChanged>k__BackingField; //Field offset: 0x10
	private Dictionary<UInt64, FriendModel> _lookupFriends; //Field offset: 0x18
	private List<FriendModel> _sortedFriends; //Field offset: 0x20
	private bool _isInitialized; //Field offset: 0x28

	public List<FriendModel> Friends
	{
		 get { } //Length: 5
	}

	public Action FriendsChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	private static UncappedSteamFriends() { }

	public UncappedSteamFriends() { }

	private void AddNewFriend(Friend friend) { }

	public void ForceFriendUpdate(ulong steamId) { }

	public List<FriendModel> get_Friends() { }

	[CompilerGenerated]
	public Action get_FriendsChanged() { }

	public void Initialize() { }

	private void OnFriendRichPresenceUpdated(Friend richPresenceUpdated) { }

	private void OnFriendUpdated(Friend friendUpdated) { }

	public void Release() { }

	[CompilerGenerated]
	public void set_FriendsChanged(Action value) { }

	public static void SteamOverlayAddFriend(ulong steamId) { }

	public bool TryGetFriendModel(ulong friendId, out FriendModel friendModel) { }

}

