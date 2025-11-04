namespace Uncapped;

public class LockedSpectatorCamera
{
	private SpectatorCameraSettings _settings; //Field offset: 0x10
	private GameServerIntegration _gameServer; //Field offset: 0x18
	private CameraController _cameraController; //Field offset: 0x20
	private SimPlayersBuffer _simPlayers; //Field offset: 0x28
	private List<InputActions> _replayActions; //Field offset: 0x30
	private Vector2 _screenSizeWorldUnits; //Field offset: 0x38
	private Vector2 _invScreenSizeWorldUnits; //Field offset: 0x40
	private uint _spectatedArmyId; //Field offset: 0x48
	private int _lastTargetFrame; //Field offset: 0x4C
	private int _nextTargetFrame; //Field offset: 0x50
	private int _maxFramePeekedAt; //Field offset: 0x54
	private int _nextCameraCutFromLastTargetFrame; //Field offset: 0x58
	private Vector3 _targetCameraPos; //Field offset: 0x5C
	private Vector3 _targetCameraCutPos; //Field offset: 0x68

	public int FramesToPeekAhead
	{
		 get { } //Length: 127
	}

	public LockedSpectatorCamera(GameServerIntegration gameServer, SpectatorCameraSettings settings, CameraController cameraController, SimPlayersBuffer simPlayers) { }

	public void CachePresentationParameters(List<InputActions> replayActions, int targetFrame) { }

	public int get_FramesToPeekAhead() { }

	private float GetScreenDisplacementPercentage(Vector3 worldDisplacement) { }

	public bool IsPeekFrameStateDefault() { }

	private bool PeekFrame(InputActions frameActions, Perspective mapPerspective, out Vector3 peekPosition) { }

	public void Reset() { }

	public void ResetPeekFrameState() { }

	private void UpdateCameraExtents() { }

	private void UpdatePeekState(int targetFrame, int replayFrameCount, out int minPeekFrame, out int maxPeekFrame) { }

	public void UpdatePresentationCamera(uint spectatedArmyId, Perspective mapPerspective, bool hardRefresh = false) { }

}

