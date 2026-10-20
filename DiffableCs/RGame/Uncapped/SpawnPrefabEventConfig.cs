namespace Uncapped;

[DisplayName("Spawn Prefab")]
public class SpawnPrefabEventConfig : UnitEventData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PrefabWithWeight, Int32> <>9__4_0; //Field offset: 0x8
		public static Func<PrefabWithWeight, GameObject> <>9__4_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <Trigger>b__4_0(PrefabWithWeight x) { }

		internal GameObject <Trigger>b__4_1(PrefabWithWeight x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__5
	{
		public static readonly <>c__5<T> <>9; //Field offset: 0x0
		public static Func<ISpawnPrefabEventProperty, Boolean> <>9__5_0; //Field offset: 0x0

		private static <>c__5`1() { }

		public <>c__5`1() { }

		internal bool <HasProperty>b__5_0(ISpawnPrefabEventProperty x) { }

	}

	public RandomPrefabConfig PrefabChoices; //Field offset: 0x18
	[SerializeReference]
	public IDuration Lifetime; //Field offset: 0x20
	[SerializeReference]
	public ISpawnPrefabEventProperty[] Properties; //Field offset: 0x28
	private GenericRandomSelector<GameObject> _prefabSelector; //Field offset: 0x30

	public SpawnPrefabEventConfig() { }

	[Conditional("UNITY_EDITOR")]
	public static void EditorPlaySoloAnimSupport(GameObject prefab) { }

	public virtual bool HasProperty() { }

	public virtual void Trigger(EventContext eventContext) { }

}

