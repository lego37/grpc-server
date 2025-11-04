namespace Steamworks;

public class SteamInput : SteamClientClass<SteamInput>
{
	[CompilerGenerated]
	private sealed class <get_Controllers>d__7 : IEnumerable<Controller>, IEnumerable, IEnumerator<Controller>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Controller <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private int <num>5__2; //Field offset: 0x24
		private int <i>5__3; //Field offset: 0x28

		private override Controller System.Collections.Generic.IEnumerator<Steamworks.Controller>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 74
		}

		[DebuggerHidden]
		public <get_Controllers>d__7(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Controller> System.Collections.Generic.IEnumerable<Steamworks.Controller>.GetEnumerator() { }

		[DebuggerHidden]
		private override Controller System.Collections.Generic.IEnumerator<Steamworks.Controller>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal const int STEAM_CONTROLLER_MAX_COUNT = 16; //Field offset: 0x0
	private static readonly InputHandle_t[] queryArray; //Field offset: 0x0
	internal static Dictionary<String, InputDigitalActionHandle_t> DigitalHandles; //Field offset: 0x8
	internal static Dictionary<String, InputAnalogActionHandle_t> AnalogHandles; //Field offset: 0x10
	internal static Dictionary<String, InputActionSetHandle_t> ActionSets; //Field offset: 0x18

	public static IEnumerable<Controller> Controllers
	{
		[IteratorStateMachine(typeof(<get_Controllers>d__7))]
		 get { } //Length: 80
	}

	internal static ISteamInput Internal
	{
		internal get { } //Length: 153
	}

	private static SteamInput() { }

	public SteamInput() { }

	[IteratorStateMachine(typeof(<get_Controllers>d__7))]
	public static IEnumerable<Controller> get_Controllers() { }

	internal static ISteamInput get_Internal() { }

	internal static InputActionSetHandle_t GetActionSetHandle(string name) { }

	internal static InputAnalogActionHandle_t GetAnalogActionHandle(string name) { }

	public static string GetDigitalActionGlyph(Controller controller, string action) { }

	internal static InputDigitalActionHandle_t GetDigitalActionHandle(string name) { }

	public static string GetPngActionGlyph(Controller controller, string action, GlyphSize size) { }

	public static string GetSvgActionGlyph(Controller controller, string action) { }

	internal virtual bool InitializeInterface(bool server) { }

	public static void RunFrame() { }

}

