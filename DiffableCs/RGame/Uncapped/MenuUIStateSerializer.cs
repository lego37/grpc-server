namespace Uncapped;

public static class MenuUIStateSerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MenuUIState, MenuUIStateJsonRepresentation> <>9__2_0; //Field offset: 0x8
		public static Func<MenuUIStateJsonRepresentation, MenuUIState> <>9__3_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal MenuUIState <DeserializeArray>b__3_0(MenuUIStateJsonRepresentation obj) { }

		internal MenuUIStateJsonRepresentation <SerializeArray>b__2_0(MenuUIState state) { }

	}

	private class MenuUIStateArrayRepresentation
	{
		public MenuUIStateJsonRepresentation[] States; //Field offset: 0x10

		public MenuUIStateArrayRepresentation() { }

	}

	private class MenuUIStateJsonRepresentation
	{
		public string ScreenName; //Field offset: 0x10
		public uint StateLabelIntKey; //Field offset: 0x18
		public string LastTriggeredUTCTime; //Field offset: 0x20
		public bool CanTrigger; //Field offset: 0x28

		public MenuUIStateJsonRepresentation() { }

	}


	public static MenuUIState[] DeserializeArray(string jsonData) { }

	private static MenuUIState DeserializeSingle(string jsonData) { }

	public static string SerializeArray(MenuUIState[] states) { }

	private static string SerializeSingle(MenuUIState state) { }

}

