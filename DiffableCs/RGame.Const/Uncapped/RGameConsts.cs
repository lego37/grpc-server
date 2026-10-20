namespace Uncapped;

[Extension]
public static class RGameConsts
{
	internal static class AI
	{
		public static readonly string RGameInstance; //Field offset: 0x0
		public static readonly string AIPlayer; //Field offset: 0x8
		public static readonly string ClientGlobalConfig; //Field offset: 0x10

		private static AI() { }

	}

	internal enum AssetMemoryBucket
	{
		Global = 0,
		Game = 1,
		PreGameMenu = 2,
		MapMeta = 3,
		DebugUI = 4,
		Announcer = 5,
		Persistent = 6,
		FTUE = 7,
	}

	internal static class AudioMixerParams
	{
		internal static class Effect
		{
			public const string MasterEQMuteAllWetness = "Effect-Master-MuteAllEQ-Wet"; //Field offset: 0x0
			public const string MasterSfxEQMuteAllWetness = "Effect-MasterSFX-MuteAllEQ-Wet"; //Field offset: 0x0
			public const string MasterDialogEQMuteAllWetness = "Effect-MasterDialog-MuteAllEQ-Wet"; //Field offset: 0x0

		}

		internal static class Volume
		{
			public const string Announcer = "Volume-Dialog_Announcer"; //Field offset: 0x0
			public const string Environment = "Volume-SFX_Environment"; //Field offset: 0x0
			public const string Master = "Volume-Master"; //Field offset: 0x0
			public const string Dialog = "Volume-Dialog_Master"; //Field offset: 0x0
			public const string Music = "Volume-Music_Master"; //Field offset: 0x0
			public const string SFX = "Volume-SFX_Master"; //Field offset: 0x0
			public const string Unit = "Volume-Dialog_Unit"; //Field offset: 0x0
			public const string UnitMovement = "Volume-SFX_UnitMovement"; //Field offset: 0x0

		}


	}

	internal enum ConfirmationColor
	{
		Select = 0,
		Confirm = 1,
		Attack = 2,
		Caution = 3,
		Default = 4,
	}

	internal static class CustomGameLobby
	{
		internal struct CustomGameConfig
		{
			[CompilerGenerated]
			private readonly int <AllianceCount>k__BackingField; //Field offset: 0x0
			[CompilerGenerated]
			private readonly int <PlayerCount>k__BackingField; //Field offset: 0x4
			[CompilerGenerated]
			private readonly int <SpectatorCapacity>k__BackingField; //Field offset: 0x8

			public int AllianceCount
			{
				[CompilerGenerated]
				[IsReadOnly]
				 get { } //Length: 3
			}

			public int MemberCapacity
			{
				 get { } //Length: 7
			}

			public int PlayerCount
			{
				[CompilerGenerated]
				[IsReadOnly]
				 get { } //Length: 4
			}

			public int SpectatorCapacity
			{
				[CompilerGenerated]
				[IsReadOnly]
				 get { } //Length: 4
			}

			public CustomGameConfig(int allianceCount, int playerCount, int spectatorCapacity) { }

			[CompilerGenerated]
			[IsReadOnly]
			public int get_AllianceCount() { }

			public int get_MemberCapacity() { }

			[CompilerGenerated]
			[IsReadOnly]
			public int get_PlayerCount() { }

			[CompilerGenerated]
			[IsReadOnly]
			public int get_SpectatorCapacity() { }

			public int GetAllianceIndex(int playerSlotIndex) { }

		}

		public static readonly CustomGameConfig CustomGame1v1Config; //Field offset: 0x0
		public static readonly CustomGameConfig CustomGame2v2Config; //Field offset: 0xC
		public static readonly GameMode[] GameModes; //Field offset: 0x18

		private static CustomGameLobby() { }

	}

	[Flags]
	internal enum DebugRenderFlags
	{
		None = 0,
		DirectionalSector = 1,
		LargeGroupAudio = 2,
		Event = 4,
		AI = 8,
		AIC = 16,
		AIT = 32,
	}

	internal static class Editor
	{
		public static readonly string DefaultEventAssetGroup; //Field offset: 0x0
		public const string BuildingPrefabPath = "Units/Buildings"; //Field offset: 0x0
		public const string CombatUnitPrefabPath = "Units/Combat Units"; //Field offset: 0x0
		public const string ProjectilePrefabPath = "Units/Projectiles"; //Field offset: 0x0
		public const string DisplayElementSource = "Display Element Source"; //Field offset: 0x0
		public const string DisplayTableSource = "Display Table Source"; //Field offset: 0x0
		public const string RGameAssetsPath = "Assets/RGame"; //Field offset: 0x0
		public static readonly String[] AssetSearchPaths; //Field offset: 0x8

		private static Editor() { }

	}

	internal static class FlowGraphScreenIds
	{
		public const uint LoadoutScreenPrefabKey = 3; //Field offset: 0x0
		public const uint SelectDeckUnitScreenPrefabKey = 7; //Field offset: 0x0

	}

	internal static class Folder
	{
		public const string StreamingAssets = "StreamingAssets"; //Field offset: 0x0
		public const string StandAloneData = "rgame_Data"; //Field offset: 0x0
		public const string SmokeTestReplay = "SmokeTestReplay"; //Field offset: 0x0
		public const string Plugins = "Plugins"; //Field offset: 0x0
		public const string X86_64 = "x86_64"; //Field offset: 0x0

	}

	internal static class Gameplay
	{
		public const bool IsMousePanInverted = True; //Field offset: 0x0
		public const bool CanFocusFireByDefault = True; //Field offset: 0x0
		public const bool StickyPriorityTargetDefault = True; //Field offset: 0x0
		public const int AutoControlGroupScheme = 0; //Field offset: 0x0

	}

	internal static class Graphics
	{
		public const int DefaultGraphicsPreset = 2; //Field offset: 0x0
		public const int CustomGraphicsPreset = 4; //Field offset: 0x0
		public const FullScreenMode DefaultScreenMode = 1; //Field offset: 0x0
		public const int UpscalingMethod = 1; //Field offset: 0x0
		public const int DefaultScreenPercentage = 90; //Field offset: 0x0
		public const int DefaultVsync = 1; //Field offset: 0x0
		public const bool DefaultCapFrameRateInMenus = True; //Field offset: 0x0

	}

	internal enum GraphicsDeviceVendors
	{
		Amd = 4098,
		Nvidia = 4318,
		Intel = 32902,
	}

	internal static class Input
	{
		public static readonly int InputActionPointerId; //Field offset: 0x0
		public const string PlayerMapName = "Player"; //Field offset: 0x0
		public const string PointerMapName = "Pointer"; //Field offset: 0x0
		public const string CosmeticMapName = "Cosmetic"; //Field offset: 0x0
		public const string UIMapName = "UI"; //Field offset: 0x0
		public const string AudioDebug = "AudioDebug"; //Field offset: 0x0
		public const string GameplayDebug = "GameplayDebug"; //Field offset: 0x0
		public const string TerminalDebug = "TerminalDebug"; //Field offset: 0x0
		public static readonly String[] DisableByDefaultList; //Field offset: 0x8

		private static Input() { }

	}

	internal static class Layer
	{
		public static readonly int Map; //Field offset: 0x0
		public static readonly int Unit; //Field offset: 0x4
		public static readonly int Default; //Field offset: 0x8
		public static readonly int EffectCollider; //Field offset: 0xC

		private static Layer() { }

	}

	internal static class LocalizationKeys
	{
		public const string UnitLocTable = "Units"; //Field offset: 0x0
		public const string CosmeticItemLocTable = "CosmeticItems"; //Field offset: 0x0
		public const string AbilityLocTable = "Abilities"; //Field offset: 0x0
		public const string NameKeySuffix = ""; //Field offset: 0x0
		public const string DescriptionKeySuffix = "_Desc"; //Field offset: 0x0
		public const string TagKeySuffix = "_Tag"; //Field offset: 0x0
		public const string LoreKeySuffix = "_Lore"; //Field offset: 0x0

	}

	[Flags]
	internal enum MainMenuTutorialFlags
	{
		None = 0,
		ProvingGrounds = 1,
		DeckBuildingRecall = 2,
		DeckBuildingGuardianShield = 4,
		DeckRecommendation = 8,
	}

	internal static class Map
	{
		public const string HeightExtension = ".height.bytes"; //Field offset: 0x0
		public const string CellDataExtension = ".cells.bytes"; //Field offset: 0x0

	}

	internal static class Matchmaking
	{
		public static GameMode[] ShowRatingAndLeagueGameModes; //Field offset: 0x0
		public static GameMode[] PartyGameModes; //Field offset: 0x8

		private static Matchmaking() { }

		public static bool IsPartyGameMode(GameMode gameMode) { }

		public static bool IsShowRatingAndLeagueGameMode(GameMode gameMode) { }

	}

	internal static class ObjectiveFramework
	{
		internal static class EVENTNAME
		{
			public static readonly string Tutorial1; //Field offset: 0x0
			public static readonly string Tutorial2; //Field offset: 0x8
			public static readonly string DeckBuildingTutorial; //Field offset: 0x10
			public static readonly string ProvingGroundsTutorial; //Field offset: 0x18

			private static EVENTNAME() { }

		}

		public static readonly string ObjectiveOwner; //Field offset: 0x0

		private static ObjectiveFramework() { }

	}

	internal static class Profile
	{
		internal static class Debug
		{
			public const string AliasedDisplayNamePostfix = "-Aliased"; //Field offset: 0x0

		}

		public const int MaxRankShown = 2000; //Field offset: 0x0

	}

	internal static class Server
	{
		public static readonly string ValidEnvironment; //Field offset: 0x0
		public static readonly string InvalidEnvironment; //Field offset: 0x8
		public static readonly int NoPortOverride; //Field offset: 0x10
		public static readonly Region Region; //Field offset: 0x14
		public static readonly int MaxJoinGameAttempts; //Field offset: 0x18
		public static readonly string UnifiedBuildVersionHeader; //Field offset: 0x20

		private static Server() { }

	}

	internal static class ShaderProperty
	{
		public const string Transparency = "_Transparency"; //Field offset: 0x0
		public const string WarpIn = "_WarpIn"; //Field offset: 0x0
		public const string DeathBlend = "_DeathBlend"; //Field offset: 0x0
		public const string Progress = "_Progress"; //Field offset: 0x0

	}

	internal enum SimulationShutdownReason
	{
		Normal = 0,
		Interrupt = 1,
	}

	internal static class Sound
	{
		public const float MasterVolumeDefault = 0; //Field offset: 0x0
		public const float DialogueVolumeDefault = 0; //Field offset: 0x0
		public const float AnnouncerVolumeDefault = 0; //Field offset: 0x0
		public const float UnitVolumeDefault = 0; //Field offset: 0x0
		public const float SFXVolumeDefault = 0; //Field offset: 0x0
		public const float EnvironmentVolumeDefault = 0; //Field offset: 0x0
		public const float UnitMovementVolumeDefault = 0; //Field offset: 0x0
		public const float MusicVolumeDefault = 0; //Field offset: 0x0
		public const int SpeakerConfiguration = -1; //Field offset: 0x0
		public const int AudioQualityDefault = 0; //Field offset: 0x0
		public static readonly Int32[] BufferSizes; //Field offset: 0x0
		public static readonly Int32[] MaxVirtualVoices; //Field offset: 0x8
		public static readonly Int32[] MaxRealVoices; //Field offset: 0x10

		private static Sound() { }

	}

	internal static class TomlConst
	{
		internal static class Environments
		{
			public const string TableName = "environments"; //Field offset: 0x0
			public const string EnvName = "name"; //Field offset: 0x0
			public const string IsValid = "isValid"; //Field offset: 0x0
			public const string Default = "default"; //Field offset: 0x0
			public const string FrontConfigKey = "frontConfig"; //Field offset: 0x0
			public const string BuildKey = "build"; //Field offset: 0x0
			public const string Name = "name"; //Field offset: 0x0
			public const string Address = "address"; //Field offset: 0x0
			public const string Port = "port"; //Field offset: 0x0
			public const string BuildAllowList = "buildAllowList"; //Field offset: 0x0
			public const string MinBuildVersion = "minBuildVersion"; //Field offset: 0x0
			public const string ServiceApiVersion = "serviceApiVersion"; //Field offset: 0x0
			public const string ApiVersionMajor = "major"; //Field offset: 0x0
			public const string ApiVersionMinor = "minor"; //Field offset: 0x0
			public const string ApiVersionPatch = "patch"; //Field offset: 0x0

		}

		public const string Title = "title"; //Field offset: 0x0

	}

	public const uint SteamApplicationId = 2820350; //Field offset: 0x0
	public const float MillisecondsToSeconds = 0,001; //Field offset: 0x0
	public const float NanosecondsToMilliseconds = 1E-06; //Field offset: 0x0
	public const uint BattlepassFinalRewardEntitlementId = 65; //Field offset: 0x0
	public static readonly int InGameUIsortingLayer; //Field offset: 0x0
	public const float FTUETimeout = 30; //Field offset: 0x0
	public const int DataImpliedSimTickRate = 20; //Field offset: 0x0
	public const float UIUpdateFPS = 0,033333335; //Field offset: 0x0
	public const HideFlags PreviewUnitPrefabFlags = 60; //Field offset: 0x0
	public const float DefaultEditorPreviewDuration = 6; //Field offset: 0x0
	public const uint MaxSubmeshPerUnit = 4; //Field offset: 0x0
	public const string GeneratorContentProperty = "generator_content"; //Field offset: 0x0
	public const string BundleProperty = "bundle"; //Field offset: 0x0
	public const string RarityPrefix = "rarity"; //Field offset: 0x0
	public const string SteamTags = "tags"; //Field offset: 0x0
	public const int SteamMaxQuantityPerStack = 50000; //Field offset: 0x0
	public const int AuthSessionTicketTimeout = 5; //Field offset: 0x0
	public const int AIUpdateSimFrameRateMS = 250; //Field offset: 0x0
	public const uint NoArmyId = 31; //Field offset: 0x0
	public const uint NoAllianceId = 31; //Field offset: 0x0
	public const uint InvalidExpansionOrder = 4294967295; //Field offset: 0x0
	public const uint MaxExpansionsPerArmy = 4; //Field offset: 0x0
	public const uint MaxNumberOfArmies = 4; //Field offset: 0x0
	public const uint MaxAlliances2V2 = 2; //Field offset: 0x0
	public const float MinVSyncFrameTimeTolerance_s = 0,004; //Field offset: 0x0
	public const uint MaxVFXPerOwner = 1; //Field offset: 0x0
	public const int AllCombatUnitsControlGroupID = 0; //Field offset: 0x0
	public const uint MaxUnitsPerArmy = 200; //Field offset: 0x0
	public const int MaxWorkerCountPerPlayer = 96; //Field offset: 0x0
	public const int MaxUnitsToPrewarmPerFrame = 5; //Field offset: 0x0
	public const int MaxGameObjectsToPrewarmPerFrame = 5; //Field offset: 0x0
	public const int AIUpdateFrequency = 5; //Field offset: 0x0
	public const uint MaxExpectedUnitTypesPerArmy = 12; //Field offset: 0x0
	public const int DetailedTrackingSlowestFrameCount = 10; //Field offset: 0x0

	private static RGameConsts() { }

	[Extension]
	public static string ToColorToggleKeyword(ConfirmationColor color) { }

}

