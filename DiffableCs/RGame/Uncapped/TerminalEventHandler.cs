namespace Uncapped;

public class TerminalEventHandler : MonoBehaviour
{
	private Terminal _terminal; //Field offset: 0x20
	private PlayerInputHandler _playerInput; //Field offset: 0x28
	private ScreenManager _screenManager; //Field offset: 0x30
	private bool _terminalWasOpen; //Field offset: 0x38

	public TerminalEventHandler() { }

	public void Init(Terminal termianl, PlayerInputHandler playerInputHandler, ScreenManager screenManager) { }

	protected void LateUpdate() { }

}

