namespace Uncapped;

public class VariableRegister : IDllConfig, IGraphicSettings, IGraphicSettingsObserver, ISmokeTestSetting, ICameraControllerModifier
{
	[CompilerGenerated]
	private sealed class <<RecurseAllLeafVariables>g__RecurseLeafs|12_1>d : IEnumerable<Variable>, IEnumerable, IEnumerator<Variable>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Variable <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private Variable variable; //Field offset: 0x28
		public Variable <>3__variable; //Field offset: 0x30
		private IEnumerator<Variable> <>7__wrap1; //Field offset: 0x38

		private override Variable System.Collections.Generic.IEnumerator<Uncapped.Variable>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <<RecurseAllLeafVariables>g__RecurseLeafs|12_1>d(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Variable> System.Collections.Generic.IEnumerable<Uncapped.Variable>.GetEnumerator() { }

		[DebuggerHidden]
		private override Variable System.Collections.Generic.IEnumerator<Uncapped.Variable>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IReaderWriter, IDType> <>9__10_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Variable>, IEnumerable`1<Variable>> <>9__12_0; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, Variable>, IEnumerable`1<Variable>> <>9__12_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal IDType <LoadInternal>b__10_0(IReaderWriter l) { }

		internal IEnumerable<Variable> <RecurseAllLeafVariables>b__12_0(KeyValuePair<String, Variable> kvp) { }

		internal IEnumerable<Variable> <RecurseAllLeafVariables>b__12_2(KeyValuePair<String, Variable> kvp) { }

	}

	internal interface IReaderWriter
	{
		[Flags]
		internal enum IDType
		{
			None = 0,
			ConfigDefault = 1,
			ConfigUser = 2,
			ConfigCmdLine = 4,
			All = 7,
		}


		public IDType ID
		{
			 get { } //Length: 0
		}

		public IDType get_ID() { }

		public bool Load() { }

		public void Save(bool force = false) { }

	}

	private static VariableRegister InstanceInternal; //Field offset: 0x0
	private const DllProfile DefaultSimDllProfile = 1; //Field offset: 0x0
	private const Flags SmokeTestFlags = 0; //Field offset: 0x0
	private const IDType SmokeTestReaderWriterType = 4; //Field offset: 0x0
	private const Flags ScreenFlags = 0; //Field offset: 0x0
	private const IDType ScreenReaderWriterType = 0; //Field offset: 0x0
	private const Flags GraphicsOptionsFlags = 3; //Field offset: 0x0
	private const IDType OptionsReaderWriterType = 2; //Field offset: 0x0
	private const Flags OptionsFlags = 7; //Field offset: 0x0
	private const Flags EnvFlags = 2; //Field offset: 0x0
	private const IDType EnvReaderWriterType = 1; //Field offset: 0x0
	private const Flags SimFlags = 8; //Field offset: 0x0
	private const IDType SimReaderWriterType = 2; //Field offset: 0x0
	private const IDType DebugReaderWriterType = 2; //Field offset: 0x0
	private const IDType AccountReaderWriterType = 2; //Field offset: 0x0
	private const Flags AccountFlags = 7; //Field offset: 0x0
	private const Flags DebugFlags = 5; //Field offset: 0x0
	public List<IReaderWriter> ReaderWriters; //Field offset: 0x10
	public Variable AccountTable; //Field offset: 0x18
	private Variable _playIntroCinematic; //Field offset: 0x20
	private Variable _menuUIStates; //Field offset: 0x28
	private Variable _decks; //Field offset: 0x30
	private Variable _buildRelease; //Field offset: 0x38
	public Action<BuildRelease> BuildReleaseChanged; //Field offset: 0x40
	public Variable DebugTable; //Field offset: 0x48
	private Variable _oneVOneArmyOffset; //Field offset: 0x50
	private Variable _twoVTwoArmyOffset; //Field offset: 0x58
	private Variable _spawnCount; //Field offset: 0x60
	private Variable _spawnUnitName; //Field offset: 0x68
	private Variable _enableFoW; //Field offset: 0x70
	private Variable _armysControlAll; //Field offset: 0x78
	private Variable _envConfigLoadIndex; //Field offset: 0x80
	private Variable _unlockAllUnits; //Field offset: 0x88
	private Variable _autoDuplicateProtectionEnabled; //Field offset: 0x90
	private Variable _enableCountDown; //Field offset: 0x98
	private Variable _simulationFPS; //Field offset: 0xA0
	private Variable _simulationSpeed; //Field offset: 0xA8
	private Variable _randomErrorRate; //Field offset: 0xB0
	private Variable _enableDpsTestStatsCollection; //Field offset: 0xB8
	private Variable _showDevNameInCosmetics; //Field offset: 0xC0
	private Variable _forceCrashGame; //Field offset: 0xC8
	private Variable _ftueForceStart; //Field offset: 0xD0
	private Variable _forceUnlockFeatures; //Field offset: 0xD8
	private Variable _ftueDisableDynamicTutorial; //Field offset: 0xE0
	private Variable _enableUiBloom; //Field offset: 0xE8
	private Variable _debugRenderFlagsVar; //Field offset: 0xF0
	public Variable GCEnabled; //Field offset: 0xF8
	private Variable _databaseDeleteProfileBeforeLogin; //Field offset: 0x100
	private Variable _databaseDeleteProfileBeforeLoginOnce; //Field offset: 0x108
	private Variable _enable1vAI; //Field offset: 0x110
	private Variable _enableReplaySimLockStep; //Field offset: 0x118
	private Variable _enableFocusFire; //Field offset: 0x120
	private Variable _enableEnvironmentLightBudgetReporting; //Field offset: 0x128
	public Variable EnvironmentArray; //Field offset: 0x130
	private Variable _targetEnvironment; //Field offset: 0x138
	private Variable _frontOverride; //Field offset: 0x140
	public Variable OptionsTable; //Field offset: 0x148
	private Variable _autoDetectGraphicsQuality; //Field offset: 0x150
	private Variable _graphicQuality; //Field offset: 0x158
	private Variable _levelOfDetail; //Field offset: 0x160
	private Variable _shaderQuality; //Field offset: 0x168
	private Variable _shadowQuality; //Field offset: 0x170
	private Variable _antiAliasingMethod; //Field offset: 0x178
	private Variable _textureQuality; //Field offset: 0x180
	private Variable _fogOfWarQuality; //Field offset: 0x188
	private Variable _vSyncCount; //Field offset: 0x190
	private Variable _screenPercentage; //Field offset: 0x198
	private Action<Int32> _screenPercentageChanged; //Field offset: 0x1A0
	private Variable _upscalingMethod; //Field offset: 0x1A8
	private Variable _capFrameRateInMenus; //Field offset: 0x1B0
	private Variable _masterVolume; //Field offset: 0x1B8
	private Variable _dialogueVolume; //Field offset: 0x1C0
	private Variable _announcerVolume; //Field offset: 0x1C8
	private Variable _unitVolume; //Field offset: 0x1D0
	private Variable _sfxVolume; //Field offset: 0x1D8
	private Variable _environmentVolume; //Field offset: 0x1E0
	private Variable _unitMovementVolume; //Field offset: 0x1E8
	private Variable _musicVolume; //Field offset: 0x1F0
	private Variable _deselectedPlaylistTrackIds; //Field offset: 0x1F8
	private Variable _speakerConfiguration; //Field offset: 0x200
	private Variable _audioQuality; //Field offset: 0x208
	private Variable _enableAudioInBackground; //Field offset: 0x210
	private Variable _mouseSensitivity; //Field offset: 0x218
	private Variable _scrollSpeedMul; //Field offset: 0x220
	private Variable _scrollMousePanSpeedMul; //Field offset: 0x228
	private Variable _mouseCursorSize; //Field offset: 0x230
	private Variable _hotkeyBindOverride; //Field offset: 0x238
	private Variable _region; //Field offset: 0x240
	private Variable _isMousePanInverted; //Field offset: 0x248
	private Variable _autoControlGroupScheme; //Field offset: 0x250
	public Variable SimulationTable; //Field offset: 0x258
	private Variable _simulationDllConfigIndex; //Field offset: 0x260
	private Variable _aiProgramDllConfigIndex; //Field offset: 0x268
	private Variable _simulationProfilingEnabled; //Field offset: 0x270
	public Variable SmokeTimeoutSec; //Field offset: 0x278
	public Variable ReplayFiles; //Field offset: 0x280
	public Variable ReplayStartFrame; //Field offset: 0x288
	public Variable ReplayEndFrame; //Field offset: 0x290
	public Variable ReplaySmokeTest; //Field offset: 0x298
	public Variable AISmokeTest; //Field offset: 0x2A0
	public Variable PerfTest; //Field offset: 0x2A8
	public Variable ProfilingOutput; //Field offset: 0x2B0
	public Variable ProfileMarkersInFile; //Field offset: 0x2B8
	public Variable PlayModeTest; //Field offset: 0x2C0
	public Variable DPSTest; //Field offset: 0x2C8
	private Variable _userFullScreenMode; //Field offset: 0x2D0
	private Variable _userRefreshRate; //Field offset: 0x2D8
	private Variable _defaultResolution; //Field offset: 0x2E0
	private Variable _resolution; //Field offset: 0x2E8
	private Variable _vSyncExternalControl; //Field offset: 0x2F0
	private Action<Tuple`2<Int32, Int32>> _resolutionChanged; //Field offset: 0x2F8

	private override event Action<Tuple`2<Int32, Int32>> Uncapped.IGraphicSettingsObserver.ResolutionChanged
	{
		private add { } //Length: 245
		private remove { } //Length: 245
	}

	private override event Action<Int32> Uncapped.IGraphicSettingsObserver.ScreenPercentageChanged
	{
		private add { } //Length: 245
		private remove { } //Length: 245
	}

	public Variable AIProgramDllConfigIndex
	{
		 get { } //Length: 8
	}

	public Variable AnnouncerVolume
	{
		 get { } //Length: 8
	}

	public Variable AntiAliasingMethod
	{
		 get { } //Length: 8
	}

	public Variable ArmyControlAll
	{
		 get { } //Length: 5
	}

	public Variable AudioQuality
	{
		 get { } //Length: 8
	}

	public Variable AutoControlGroupScheme
	{
		 get { } //Length: 8
	}

	public Variable AutoDetectGraphicsQuality
	{
		 get { } //Length: 8
	}

	public Variable AutoDuplicateProtectionEnabled
	{
		 get { } //Length: 8
	}

	public Variable BuildRelease
	{
		 get { } //Length: 5
	}

	public Variable CapFrameRateInMenus
	{
		 get { } //Length: 8
	}

	public Variable DatabaseDeleteProfileBeforeLogin
	{
		 get { } //Length: 8
	}

	public Variable DatabaseDeleteProfileBeforeLoginOnce
	{
		 get { } //Length: 8
	}

	public DebugRenderFlags DebugRenderFlags
	{
		 get { } //Length: 109
		 set { } //Length: 92
	}

	public Variable DebugRenderFlagsVar
	{
		 get { } //Length: 8
	}

	public Variable Decks
	{
		 get { } //Length: 5
	}

	public Variable DefaultResolution
	{
		 get { } //Length: 8
	}

	public Variable DeselectedPlaylistTrackIds
	{
		 get { } //Length: 8
	}

	public Variable DialogueVolume
	{
		 get { } //Length: 8
	}

	public Variable Enable1vAI
	{
		 get { } //Length: 8
	}

	public Variable EnableAudioInBackground
	{
		 get { } //Length: 8
	}

	public Variable EnableCountDown
	{
		 get { } //Length: 8
	}

	public Variable EnableDpsTestStatsCollection
	{
		 get { } //Length: 8
	}

	public Variable EnableEnvironmentLightBudgetReporting
	{
		 get { } //Length: 8
	}

	public Variable EnableFocusFire
	{
		 get { } //Length: 8
	}

	public Variable EnableFoW
	{
		 get { } //Length: 5
	}

	public Variable EnableReplaySimLockStep
	{
		 get { } //Length: 8
	}

	public Variable EnableUiBloom
	{
		 get { } //Length: 8
	}

	public Variable EnvConfigLoadIndex
	{
		 get { } //Length: 8
	}

	public Variable EnvironmentVolume
	{
		 get { } //Length: 8
	}

	public Variable FogOfWarQuality
	{
		 get { } //Length: 8
	}

	public Variable ForceCrashGame
	{
		 get { } //Length: 8
	}

	public Variable ForceUnlockFeatures
	{
		 get { } //Length: 8
	}

	public Variable FrontOverride
	{
		 get { } //Length: 8
	}

	public Variable FTUEDisableDynamicTutorial
	{
		 get { } //Length: 8
	}

	public Variable FTUEForceStart
	{
		 get { } //Length: 8
	}

	public Variable GraphicQuality
	{
		 get { } //Length: 8
	}

	public Variable HotkeyBindOverride
	{
		 get { } //Length: 8
	}

	public static VariableRegister Instance
	{
		 get { } //Length: 329
	}

	public Variable IsMousePanInverted
	{
		 get { } //Length: 8
	}

	public Variable LevelOfDetail
	{
		 get { } //Length: 8
	}

	public Variable MasterVolume
	{
		 get { } //Length: 8
	}

	public Variable MenuUIStates
	{
		 get { } //Length: 5
	}

	public Variable MouseCursorSize
	{
		 get { } //Length: 8
	}

	public Variable MouseSensitivity
	{
		 get { } //Length: 8
	}

	public Variable MusicVolume
	{
		 get { } //Length: 8
	}

	public Variable OneVOneArmyOffset
	{
		 get { } //Length: 5
	}

	public Variable PlayIntroCinematic
	{
		 get { } //Length: 5
	}

	public Variable RandomErrorRate
	{
		 get { } //Length: 8
	}

	public Variable Region
	{
		 get { } //Length: 8
	}

	public Variable Resolution
	{
		 get { } //Length: 8
	}

	public Variable ScreenPercentage
	{
		 get { } //Length: 8
	}

	public Action<Int32> ScreenPercentageChanged
	{
		 get { } //Length: 8
	}

	public Variable ScrollMousePanSpeedMultiplier
	{
		 get { } //Length: 8
	}

	public Variable ScrollSpeedMultiplier
	{
		 get { } //Length: 8
	}

	public Variable SFXVolume
	{
		 get { } //Length: 8
	}

	public Variable ShaderQuality
	{
		 get { } //Length: 8
	}

	public Variable ShadowQuality
	{
		 get { } //Length: 8
	}

	public Variable ShowDevNameInCosmetics
	{
		 get { } //Length: 8
	}

	public Variable SimulationDllConfigIndex
	{
		 get { } //Length: 8
	}

	public Variable SimulationFPS
	{
		 get { } //Length: 8
	}

	public Variable SimulationProfilingEnabled
	{
		 get { } //Length: 8
	}

	public Variable SimulationSpeed
	{
		 get { } //Length: 8
	}

	public Variable SpawnCount
	{
		 get { } //Length: 5
	}

	public Variable SpawnUnitName
	{
		 get { } //Length: 5
	}

	public Variable SpeakerConfiguration
	{
		 get { } //Length: 8
	}

	public Variable TargetEnvironment
	{
		 get { } //Length: 8
	}

	public Variable TextureQuality
	{
		 get { } //Length: 8
	}

	public Variable TwoVTwoArmyOffset
	{
		 get { } //Length: 5
	}

	private override float Uncapped.ICameraControllerModifier.ScrollMousePanSpeedMul
	{
		private get { } //Length: 78
	}

	private override float Uncapped.ICameraControllerModifier.ScrollSpeedMul
	{
		private get { } //Length: 78
	}

	private override DllProfile Uncapped.IDllConfig.AIProgramDllConfigIndex
	{
		private get { } //Length: 78
		private set { } //Length: 92
	}

	private override DllProfile Uncapped.IDllConfig.SimulationDllConfigIndex
	{
		private get { } //Length: 78
		private set { } //Length: 92
	}

	private override bool Uncapped.IDllConfig.SimulationProfilingEnabled
	{
		private get { } //Length: 78
		private set { } //Length: 88
	}

	private override Tuple<Int32, Int32> Uncapped.IGraphicSettings.Resolution
	{
		private get { } //Length: 78
		private set { } //Length: 94
	}

	private override float Uncapped.ISmokeTestSetting.SmokeTimeoutSecond
	{
		private get { } //Length: 78
	}

	public Variable UnitMovementVolume
	{
		 get { } //Length: 8
	}

	public Variable UnitVolume
	{
		 get { } //Length: 8
	}

	public Variable UnlockAllUnits
	{
		 get { } //Length: 8
	}

	public Variable UpscalingMethod
	{
		 get { } //Length: 8
	}

	public Variable UserFullScreenMode
	{
		 get { } //Length: 8
	}

	public Variable UserRefreshRate
	{
		 get { } //Length: 8
	}

	public Variable VSyncCount
	{
		 get { } //Length: 8
	}

	public Variable VSyncExternalControl
	{
		 get { } //Length: 8
	}

	public VariableRegister() { }

	[CompilerGenerated]
	private void <CreateBuildVariables>b__34_0(Variable value) { }

	[CompilerGenerated]
	private void <CreateOptionVariables>b__141_0(Variable value) { }

	[CompilerGenerated]
	private void <CreateScreenVariables>b__290_0(Variable value) { }

	[CompilerGenerated]
	[IteratorStateMachine(typeof(<<RecurseAllLeafVariables>g__RecurseLeafs|12_1>d))]
	internal static IEnumerable<Variable> <RecurseAllLeafVariables>g__RecurseLeafs|12_1(Variable variable) { }

	public void CleanProfileProvingGroundsComplete() { }

	public static void CleanUp() { }

	private void CreateAccountVariables() { }

	private void CreateBuildVariables() { }

	private void CreateDebugVariables() { }

	private void CreateEnvironmentVariables() { }

	private void CreateOptionVariables() { }

	private void CreateScreenVariables() { }

	private void CreateSimulationVariables() { }

	private void CreateSmokeTestVariables() { }

	public Variable get_AIProgramDllConfigIndex() { }

	public Variable get_AnnouncerVolume() { }

	public Variable get_AntiAliasingMethod() { }

	public Variable get_ArmyControlAll() { }

	public Variable get_AudioQuality() { }

	public Variable get_AutoControlGroupScheme() { }

	public Variable get_AutoDetectGraphicsQuality() { }

	public Variable get_AutoDuplicateProtectionEnabled() { }

	public Variable get_BuildRelease() { }

	public Variable get_CapFrameRateInMenus() { }

	public Variable get_DatabaseDeleteProfileBeforeLogin() { }

	public Variable get_DatabaseDeleteProfileBeforeLoginOnce() { }

	public DebugRenderFlags get_DebugRenderFlags() { }

	public Variable get_DebugRenderFlagsVar() { }

	public Variable get_Decks() { }

	public Variable get_DefaultResolution() { }

	public Variable get_DeselectedPlaylistTrackIds() { }

	public Variable get_DialogueVolume() { }

	public Variable get_Enable1vAI() { }

	public Variable get_EnableAudioInBackground() { }

	public Variable get_EnableCountDown() { }

	public Variable get_EnableDpsTestStatsCollection() { }

	public Variable get_EnableEnvironmentLightBudgetReporting() { }

	public Variable get_EnableFocusFire() { }

	public Variable get_EnableFoW() { }

	public Variable get_EnableReplaySimLockStep() { }

	public Variable get_EnableUiBloom() { }

	public Variable get_EnvConfigLoadIndex() { }

	public Variable get_EnvironmentVolume() { }

	public Variable get_FogOfWarQuality() { }

	public Variable get_ForceCrashGame() { }

	public Variable get_ForceUnlockFeatures() { }

	public Variable get_FrontOverride() { }

	public Variable get_FTUEDisableDynamicTutorial() { }

	public Variable get_FTUEForceStart() { }

	public Variable get_GraphicQuality() { }

	public Variable get_HotkeyBindOverride() { }

	public static VariableRegister get_Instance() { }

	public Variable get_IsMousePanInverted() { }

	public Variable get_LevelOfDetail() { }

	public Variable get_MasterVolume() { }

	public Variable get_MenuUIStates() { }

	public Variable get_MouseCursorSize() { }

	public Variable get_MouseSensitivity() { }

	public Variable get_MusicVolume() { }

	public Variable get_OneVOneArmyOffset() { }

	public Variable get_PlayIntroCinematic() { }

	public Variable get_RandomErrorRate() { }

	public Variable get_Region() { }

	public Variable get_Resolution() { }

	public Variable get_ScreenPercentage() { }

	public Action<Int32> get_ScreenPercentageChanged() { }

	public Variable get_ScrollMousePanSpeedMultiplier() { }

	public Variable get_ScrollSpeedMultiplier() { }

	public Variable get_SFXVolume() { }

	public Variable get_ShaderQuality() { }

	public Variable get_ShadowQuality() { }

	public Variable get_ShowDevNameInCosmetics() { }

	public Variable get_SimulationDllConfigIndex() { }

	public Variable get_SimulationFPS() { }

	public Variable get_SimulationProfilingEnabled() { }

	public Variable get_SimulationSpeed() { }

	public Variable get_SpawnCount() { }

	public Variable get_SpawnUnitName() { }

	public Variable get_SpeakerConfiguration() { }

	public Variable get_TargetEnvironment() { }

	public Variable get_TextureQuality() { }

	public Variable get_TwoVTwoArmyOffset() { }

	public Variable get_UnitMovementVolume() { }

	public Variable get_UnitVolume() { }

	public Variable get_UnlockAllUnits() { }

	public Variable get_UpscalingMethod() { }

	public Variable get_UserFullScreenMode() { }

	public Variable get_UserRefreshRate() { }

	public Variable get_VSyncCount() { }

	public Variable get_VSyncExternalControl() { }

	public Dictionary<String, Variable> GetAllVariables(IDType writers = 7, bool includePrivate = false, Flags varFlags = 0) { }

	public static void Init() { }

	public static bool IsInitialized() { }

	public static void Load() { }

	private void LoadInternal() { }

	private void OnGCChanged(Variable variable) { }

	public IEnumerable<Variable> RecurseAllLeafVariables(IDType writers = 7, bool includePrivate = false, Flags varFlags = 0) { }

	public void RegisterCallbacks() { }

	public void ResetLaunchOptions() { }

	private void SaveVar(Variable var) { }

	public void set_DebugRenderFlags(DebugRenderFlags value) { }

	public bool ShouldDeleteProfileBeforeLogin() { }

	private override float Uncapped.ICameraControllerModifier.get_ScrollMousePanSpeedMul() { }

	private override float Uncapped.ICameraControllerModifier.get_ScrollSpeedMul() { }

	private override DllProfile Uncapped.IDllConfig.get_AIProgramDllConfigIndex() { }

	private override DllProfile Uncapped.IDllConfig.get_SimulationDllConfigIndex() { }

	private override bool Uncapped.IDllConfig.get_SimulationProfilingEnabled() { }

	private override void Uncapped.IDllConfig.set_AIProgramDllConfigIndex(DllProfile value) { }

	private override void Uncapped.IDllConfig.set_SimulationDllConfigIndex(DllProfile value) { }

	private override void Uncapped.IDllConfig.set_SimulationProfilingEnabled(bool value) { }

	private override Tuple<Int32, Int32> Uncapped.IGraphicSettings.get_Resolution() { }

	private override void Uncapped.IGraphicSettings.set_Resolution(Tuple<Int32, Int32> value) { }

	private override void Uncapped.IGraphicSettingsObserver.add_ResolutionChanged(Action<Tuple`2<Int32, Int32>> value) { }

	private override void Uncapped.IGraphicSettingsObserver.add_ScreenPercentageChanged(Action<Int32> value) { }

	private override void Uncapped.IGraphicSettingsObserver.remove_ResolutionChanged(Action<Tuple`2<Int32, Int32>> value) { }

	private override void Uncapped.IGraphicSettingsObserver.remove_ScreenPercentageChanged(Action<Int32> value) { }

	private override float Uncapped.ISmokeTestSetting.get_SmokeTimeoutSecond() { }

	public void UnregisterCallbacks() { }

	public void Write(IDType writerID) { }

}

