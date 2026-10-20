namespace UnityEngine.UI.Extensions;

public static class UIExtensionsInputManager
{

	public static Vector3 MousePosition
	{
		 get { } //Length: 111
	}

	public static Vector3 MouseScrollDelta
	{
		 get { } //Length: 127
	}

	public static Vector3 get_MousePosition() { }

	public static Vector3 get_MouseScrollDelta() { }

	public static float GetAxisRaw(string axis) { }

	public static bool GetButton(string input) { }

	public static bool GetButtonDown(string input) { }

	public static bool GetButtonUp(string input) { }

	public static bool GetKey(KeyCode key) { }

	public static bool GetKeyDown(KeyCode key) { }

	public static bool GetKeyUp(KeyCode key) { }

	public static bool GetMouseButton(int button) { }

	public static bool GetMouseButtonDown(int button) { }

	public static bool GetMouseButtonUp(int button) { }

}

