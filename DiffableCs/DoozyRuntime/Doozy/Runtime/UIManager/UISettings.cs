namespace Doozy.Runtime.UIManager;

public static class UISettings
{
	[CompilerGenerated]
	private static bool <initialized>k__BackingField; //Field offset: 0x0
	[ClearOnReload(0)]
	private static int s_interactionsDisableLevel; //Field offset: 0x4

	[ClearOnReload(False)]
	private static bool initialized
	{
		[CompilerGenerated]
		private get { } //Length: 59
		[CompilerGenerated]
		private set { } //Length: 64
	}

	public static bool interactionsDisabled
	{
		 get { } //Length: 63
	}

	public static void DisableUIInteractions() { }

	public static void EnableUIInteractions(bool byForce = false) { }

	[CompilerGenerated]
	private static bool get_initialized() { }

	public static bool get_interactionsDisabled() { }

	private static void Initialize() { }

	[CompilerGenerated]
	private static void set_initialized(bool value) { }

}

