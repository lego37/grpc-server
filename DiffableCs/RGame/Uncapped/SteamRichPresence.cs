namespace Uncapped;

public static class SteamRichPresence
{
	internal struct RichPresenceCachedState
	{
		public ServiceHandle FrontHandle; //Field offset: 0x0
		public GameConnectionInfo GameConnectionInfo; //Field offset: 0x8
		public string Environment; //Field offset: 0x10
		public IntKey<CosmeticItem> BannerKey; //Field offset: 0x18
		public IntKey<CosmeticItem> PortraitKey; //Field offset: 0x1C
		public string GameStatusValue; //Field offset: 0x20
		public PlayerPartyStatus PartyStatus; //Field offset: 0x28
		public GameMode GameMode; //Field offset: 0x2C
		public int HighestExternalRating; //Field offset: 0x30
		public MatchmakingLeague HighestLeague; //Field offset: 0x34
		public string FilteredName; //Field offset: 0x38

	}

	public static bool IsAliased; //Field offset: 0x0
	private const string AliasedKey = "aliased"; //Field offset: 0x0
	private const string StatusStandard = "#StatusStandard"; //Field offset: 0x0
	private const string StatusAtMainMenu = "AtMainMenu"; //Field offset: 0x0
	private const string StatusSpectating = "Spectating"; //Field offset: 0x0
	private const string StatusInQueue1v1 = "InQueue1v1"; //Field offset: 0x0
	private const string StatusInQueue2v2 = "InQueue2v2"; //Field offset: 0x0
	private const string FilteredNameKeyAliased = "aliased_filtered_name"; //Field offset: 0x0
	private const string StatusInQueue2vAI = "InQueue2vAI"; //Field offset: 0x0
	private const string StatusPlaying2v2 = "Playing2v2"; //Field offset: 0x0
	private const string StatusInCustomGameLobby = "InCustomGameLobby"; //Field offset: 0x0
	private const string StatusPlaying1v1CustomGame = "Playing1v1_Custom"; //Field offset: 0x0
	private const string StatusPlaying2v2CustomGame = "Playing2v2_Custom"; //Field offset: 0x0
	private const string StatusPlayingTutorial = "PlayingTutorial"; //Field offset: 0x0
	private const string StatusPlaying1vAI = "Playing1vAI"; //Field offset: 0x0
	private const string StatusPlaying1v1 = "Playing1v1"; //Field offset: 0x0
	private const string FrontHandleKeyAliased = "aliased_front_handle"; //Field offset: 0x0
	private const string EnvironmentKeyAliased = "aliased_environment"; //Field offset: 0x0
	private const string GameStatusKeyAliased = "aliased_game_status"; //Field offset: 0x0
	private const string SteamDisplayKeyBase = "steam_display"; //Field offset: 0x0
	private const string GameKeyBase = "game"; //Field offset: 0x0
	private const string RatingAndLeagueKeyBase = "rating_and_league"; //Field offset: 0x0
	private const string PortraitAndBannerBase = "portrait_and_banner"; //Field offset: 0x0
	private const string PartyStatusKeyBase = "party_status"; //Field offset: 0x0
	private const string GameStatusKeyBase = "game_status"; //Field offset: 0x0
	private const string EnvironmentKeyBase = "environment"; //Field offset: 0x0
	private const string FrontHandleKeyBase = "front_handle"; //Field offset: 0x0
	private const string FilteredNameKeyBase = "filtered_name"; //Field offset: 0x0
	private const string SteamAliasedPrefix = "aliased_"; //Field offset: 0x0
	private const string SteamDisplayKeyAliased = "aliased_steam_display"; //Field offset: 0x0
	private const string GameKeyAliased = "aliased_game"; //Field offset: 0x0
	private const string RatingAndLeagueKeyAliased = "aliased_rating_and_league"; //Field offset: 0x0
	private const string PortraitAndBannerAliased = "aliased_portrait_and_banner"; //Field offset: 0x0
	private const string PartyStatusKeyAliased = "aliased_party_status"; //Field offset: 0x0
	private const string StatusPlaying2vAI = "Playing2vAI"; //Field offset: 0x0
	private static RichPresenceCachedState CachedState; //Field offset: 0x8

	private static string EnvironmentKey
	{
		private get { } //Length: 129
	}

	private static string FilteredNameKey
	{
		private get { } //Length: 129
	}

	private static string FrontHandleKey
	{
		private get { } //Length: 129
	}

	private static string GameKey
	{
		private get { } //Length: 129
	}

	private static string GameStatusKey
	{
		private get { } //Length: 129
	}

	private static string PartyStatusKey
	{
		private get { } //Length: 129
	}

	private static string PortraitAndBannerKey
	{
		private get { } //Length: 129
	}

	private static string RatingAndLeagueKey
	{
		private get { } //Length: 129
	}

	private static string SteamDisplayKey
	{
		private get { } //Length: 129
	}

	private static SteamRichPresence() { }

	public static void ClearCurrentGame() { }

	public static void ClearGameStatus() { }

	public static void EnterMainMenu() { }

	private static string get_EnvironmentKey() { }

	private static string get_FilteredNameKey() { }

	private static string get_FrontHandleKey() { }

	private static string get_GameKey() { }

	private static string get_GameStatusKey() { }

	private static string get_PartyStatusKey() { }

	private static string get_PortraitAndBannerKey() { }

	private static string get_RatingAndLeagueKey() { }

	private static string get_SteamDisplayKey() { }

	public static bool GetAliased(ref Friend friend) { }

	public static ValueTuple<IntKey`1<CosmeticItem>, IntKey`1<CosmeticItem>> GetBannerAndPortrait(bool aliased, ref Friend friend) { }

	public static GameConnectionInfo GetCurrentGame(bool aliased, ref Friend friend) { }

	public static string GetEnvironment(bool aliased, ref Friend friend) { }

	public static ValueTuple<Int32, MatchmakingLeague, GameMode> GetExternalRatingAndLeague(bool aliased, ref Friend friend) { }

	public static string GetFilteredName(ref Friend friend) { }

	public static ServiceHandle GetFrontHandle(bool aliased, ref Friend friend) { }

	public static PlayerPartyStatus GetPartyStatus(bool aliased, ref Friend friend) { }

	public static string GetSteamDisplay(bool aliased, ref Friend friend) { }

	public static void InCustomGameLobby() { }

	public static void Init(PlayerHandleWithName playerHandle, ServiceHandle frontHandle, string environment, IntKey<CosmeticItem> bannerKey, IntKey<CosmeticItem> portraitKey, MatchmakingRating highestRating) { }

	public static void OnSteamConnected() { }

	public static void Playing1v1() { }

	public static void Playing1v1CustomGame() { }

	public static void Playing1vAI() { }

	public static void Playing2v2() { }

	public static void Playing2v2CustomGame() { }

	public static void Playing2vAI() { }

	public static void PlayingTutorial() { }

	public static void Queue1v1() { }

	public static void Queue2v2() { }

	public static void Queue2vAI() { }

	private static void Quit() { }

	public static void Reset() { }

	public static void SetAliased(bool aliased) { }

	public static void SetBannerAndPortrait(IntKey<CosmeticItem> banner, IntKey<CosmeticItem> portrait) { }

	public static void SetCurrentGame(GameConnectionInfo gameInfo) { }

	public static void SetEnvironment(string environment) { }

	public static void SetExternalRatingAndLeague(GameMode gamemode, int externalRating, MatchmakingLeague league) { }

	public static void SetFilteredName(string filteredName) { }

	public static void SetFrontHandle(ServiceHandle frontHandle) { }

	public static void SetPartyStatus(PlayerPartyStatus partyStatus) { }

	public static void Spectating() { }

	private static void UpdateRichPresenceGameStatusKeyHelper(string gameStatusValue) { }

}

