namespace Uncapped;

public class CursorManager : MonoBehaviour
{
	private const uint SPI_SETMOUSESPEED = 113; //Field offset: 0x0
	private const uint SPI_SETCURSORBASESIZE = 8233; //Field offset: 0x0
	private const uint SPI_GETCURSORBASESIZE = 8232; //Field offset: 0x0
	private const uint SPI_GETMOUSESPEED = 112; //Field offset: 0x0
	private CameraController _cameraController; //Field offset: 0x20
	private UnitSelector _unitSelector; //Field offset: 0x28
	private MinimapManager _minimapManager; //Field offset: 0x30
	[SerializeField]
	private IntKey<CursorElement> _upPan; //Field offset: 0x38
	[SerializeField]
	private IntKey<CursorElement> _downPan; //Field offset: 0x3C
	[SerializeField]
	private IntKey<CursorElement> _leftPan; //Field offset: 0x40
	[SerializeField]
	private IntKey<CursorElement> _rightPan; //Field offset: 0x44
	[SerializeField]
	private IntKey<CursorElement> _invalidEnemySelect; //Field offset: 0x48
	[SerializeField]
	private IntKey<CursorElement> _enemySelect; //Field offset: 0x4C
	[SerializeField]
	private IntKey<CursorElement> _friendlySelect; //Field offset: 0x50
	[SerializeField]
	private IntKey<CursorElement> _enterTarget; //Field offset: 0x54
	[SerializeField]
	private IntKey<CursorElement> _loadTarget; //Field offset: 0x58
	[SerializeField]
	private IntKey<CursorElement> _minimapHover; //Field offset: 0x5C
	[SerializeField]
	private IntKey<CursorElement> _minimapAbility; //Field offset: 0x60
	private CursorElement _abilityHoverCursor; //Field offset: 0x68
	private CursorElement _abilityTargetCursor; //Field offset: 0x70
	private CursorElement _previousSetCursor; //Field offset: 0x78
	private bool _isDragSelectingLastFrame; //Field offset: 0x80
	private bool _isInitialized; //Field offset: 0x81
	[CompilerGenerated]
	private int <DefaultMouseSpeed>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private int <DefaultCursorSize>k__BackingField; //Field offset: 0x88

	private CursorElement ActivePanCursor
	{
		private get { } //Length: 170
	}

	public private int DefaultCursorSize
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private int DefaultMouseSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public CursorManager() { }

	private void ApplyUserCursorSetting() { }

	private CursorElement get_ActivePanCursor() { }

	[CompilerGenerated]
	public int get_DefaultCursorSize() { }

	[CompilerGenerated]
	public int get_DefaultMouseSpeed() { }

	private int GetSystemParameterValue(uint parameter) { }

	public void HandleApplicationQuit() { }

	public void Init(IGameDependenciesProvider gameDeps, CameraController cameraController, UnitSelector unitSelector) { }

	protected void OnApplicationFocus(bool focus) { }

	private void OnInGameUICreated(InGameUICreatedSignal signal) { }

	public void ProcessUpdate() { }

	private void ResetCursorToSystemDefault() { }

	[CompilerGenerated]
	private void set_DefaultCursorSize(int value) { }

	[CompilerGenerated]
	private void set_DefaultMouseSpeed(int value) { }

	public void SetAbilityMouseOverCursor(CursorElement element) { }

	public void SetCursorSize(uint size) { }

	public void SetMouseSensitivity(uint speed) { }

	public void StartAbilityTargetCursor(CursorElement element) { }

	public void StopAbilityTargetCursor() { }

	[DefaultDllImportSearchPaths(DllImportSearchPath::UserDirectories (1024))]
	private static bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni) { }

	[DefaultDllImportSearchPaths(DllImportSearchPath::UserDirectories (1024))]
	private static bool SystemParametersInfo(uint uiAction, uint uiParam, uint pvParam, uint fWinIni) { }

}

