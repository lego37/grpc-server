namespace Uncapped;

[CreateAssetMenu(fileName = "GameModeConfigList", menuName = "Scriptable Objects/Game Data/GameModeConfigList")]
public class GameModeConfigList : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameModeConfig, Boolean> <>9__2_0; //Field offset: 0x8
		public static Func<GameModeConfig, GameMode> <>9__2_1; //Field offset: 0x10
		public static Func<IGrouping`2<GameMode, GameModeConfig>, <>f__AnonymousType1`2<GameMode, Int32>> <>9__2_2; //Field offset: 0x18
		public static Func<<>f__AnonymousType1`2<GameMode, Int32>, Boolean> <>9__2_3; //Field offset: 0x20
		public static Func<<>f__AnonymousType1`2<GameMode, Int32>, GameMode> <>9__2_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <ValidateAvailableModes>b__2_0(GameModeConfig x) { }

		internal GameMode <ValidateAvailableModes>b__2_1(GameModeConfig x) { }

		internal <>f__AnonymousType1<GameMode, Int32> <ValidateAvailableModes>b__2_2(IGrouping<GameMode, GameModeConfig> x) { }

		internal bool <ValidateAvailableModes>b__2_3(<>f__AnonymousType1<GameMode, Int32> x) { }

		internal GameMode <ValidateAvailableModes>b__2_4(<>f__AnonymousType1<GameMode, Int32> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public GameMode mode; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <GetConfigForMode>b__0(GameModeConfig x) { }

	}

	public GameModeConfig[] AvailableModes; //Field offset: 0x18

	public GameModeConfigList() { }

	public GameModeConfig GetConfigForMode(GameMode mode) { }

	private bool ValidateAvailableModes(GameModeConfig[] list, ref string errorMessage) { }

}

