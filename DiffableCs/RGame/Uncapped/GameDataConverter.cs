namespace Uncapped;

[CreateAssetMenu(fileName = "GameModeConverter", menuName = "Scriptable Objects/Game Data/GameModeConverter")]
public class GameDataConverter : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__8
	{
		public static readonly <>c__8<T1, T2> <>9; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__8_0; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__8_1; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__8_2; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__8_3; //Field offset: 0x0

		private static <>c__8`2() { }

		public <>c__8`2() { }

		internal bool <GetConfigTypeList>b__8_0(Type x) { }

		internal bool <GetConfigTypeList>b__8_1(Type x) { }

		internal bool <GetConfigTypeList>b__8_2(Type x) { }

		internal bool <GetConfigTypeList>b__8_3(Type x) { }

	}

	[SerializeReference]
	public IToProtoConverter GlobalConfigConverter; //Field offset: 0x18
	[SerializeReference]
	public IToProtoConverter AbilityConfigConverter; //Field offset: 0x20
	[SerializeReference]
	public IToProtoConverter ArmiesConverter; //Field offset: 0x28
	[SerializeReference]
	public IToProtoConverter InitialActionConverter; //Field offset: 0x30

	public GameDataConverter() { }

	private IEnumerable<Type> GetAbilityConfigTypeList() { }

	private IEnumerable<Type> GetArmyConfigTypeList() { }

	private IEnumerable<Type> GetConfigTypeList() { }

	private IEnumerable<Type> GetGlobalConfigTypeList() { }

	private IEnumerable<Type> GetInitialActionsConfigTypeList() { }

}

