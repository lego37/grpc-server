namespace Uncapped;

[Extension]
public static class AssetMemoryExtension
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ISpawnPrefabEventProperty, Boolean> <>9__13_0; //Field offset: 0x8
		public static Action<AsyncOperationHandle`1<Material>> <>9__15_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <GatherSubmeshPrefabReference>b__13_0(ISpawnPrefabEventProperty x) { }

		internal void <LoadEventMaterialReference>b__15_0(AsyncOperationHandle<Material> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public Action<IntKey`1<UnitType>> onUnitFinishLoading; //Field offset: 0x10
		public IntKey<UnitType> unitType; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal void <LoadUnitAsset>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public Action<AsyncOperationHandle`1<String>> cb; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal void <GetLocalizedString>b__0(AsyncOperationHandle<String> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public Action<AsyncOperationHandle`1<AudioClip>> cb; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal void <GetLocalizedAudioClipWithCallback>b__0(AsyncOperationHandle<AudioClip> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public string debugName; //Field offset: 0x10
		public Action<AsyncOperationHandle`1<SoundCollection>> cb; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal void <PreloadLocalizedSoundCollectionWithCallback>b__0(AsyncOperationHandle<SoundCollection> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public UnitType unitElement; //Field offset: 0x10
		public IntKey<EventCollection>[] unitCosmeticEvents; //Field offset: 0x18
		public uint bucket; //Field offset: 0x20
		public CosmeticItem armyColors; //Field offset: 0x28
		public UnitLoadedResultCache resultCache; //Field offset: 0x30

		public <>c__DisplayClass6_0() { }

		internal void <LoadUnitAsset_Internal>b__0(AsyncOperationHandle<GameObject> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_1
	{
		public int eventLoaded; //Field offset: 0x10
		public int submeshsDetected; //Field offset: 0x14
		public int maxEventToLoad; //Field offset: 0x18
		public Unit unit; //Field offset: 0x20
		public <>c__DisplayClass6_0 CS$<>8__locals1; //Field offset: 0x28

		public <>c__DisplayClass6_1() { }

		internal void <LoadUnitAsset_Internal>g__OnSubmeshLoaded|1(List<GameObject> submeshes) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public CosmeticItem armyColors; //Field offset: 0x10
		public uint bucket; //Field offset: 0x18
		public UnitLoadedResultCache resultCache; //Field offset: 0x20
		public UnitType unitType; //Field offset: 0x28

		public <>c__DisplayClass7_0() { }

		internal void <LoadFallbackSubmesh>b__0(AsyncOperationHandle<EventConfigAsset> result) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public CosmeticItem armyColors; //Field offset: 0x10
		public uint bucket; //Field offset: 0x18
		public Action<List`1<GameObject>> onSubmeshLoaded; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		internal void <LoadEventCollection>b__0(AsyncOperationHandle<EventConfigAsset> result) { }

	}

	internal class UnitLoadedResultCache
	{
		public HashSet<IntKey`1<UnitType>> UnitFullyLoaded; //Field offset: 0x10

		public UnitLoadedResultCache() { }

	}


	public static void DebugLoadEverything(uint bucket) { }

	public static void GatherSubmeshPrefabReference(IUnitEventData eventData, List<GameObject> appendList) { }

	public static void GatherSubmeshPrefabReference(UnitStateEvent[] events, List<GameObject> appendList) { }

	public static void GatherSubmeshPrefabReference(EventConfigAsset eventConfig, List<GameObject> appendList) { }

	[Extension]
	public static T GetLoadedAsset(AssetReference assetRef, uint bucket) { }

	[Extension]
	public static GameObject GetLoadedUnitAsset(UnitType unitType) { }

	public static void GetLocalizedAudioClipAndWait(LocalizedAudioClip locAudio, Action<AudioClip> cb) { }

	public static void GetLocalizedAudioClipWithCallback(LocalizedAudioClip locAudio, Action<AsyncOperationHandle`1<AudioClip>> cb) { }

	public static void GetLocalizedString(LocalizedString locString, IList<Object> args, Action<AsyncOperationHandle`1<String>> cb) { }

	[Extension]
	public static void LoadEventCollection(IntKey<EventCollection> eventCollectionKey, CosmeticItem armyColors, uint bucket, Action<List`1<GameObject>> onSubmeshLoaded) { }

	[Extension]
	public static void LoadEventCollections(IntKey<EventCollection>[] eventCollectionKeys, CosmeticItem armyColors, uint bucket, Action<List`1<GameObject>> onSubmeshLoaded) { }

	private static void LoadEventLocalizedAudio(IUnitEventData eventData) { }

	private static void LoadEventMaterialReference(IUnitEventData eventData, CosmeticItem armyColors, uint bucket) { }

	private static void LoadEventsFromUnitStateEvents(UnitStateEvent[] events, CosmeticItem armyColors, uint bucket) { }

	private static void LoadFallbackSubmesh(uint bucket, Unit unit, UnitType unitType, CosmeticItem armyColors, UnitLoadedResultCache resultCache) { }

	public static void LoadLocalizedAudio(AudioContainer container) { }

	[Extension]
	public static void LoadUnitAsset(IntKey<UnitType> unitType, StaticGameData staticGameData, uint bucket, IntKey<EventCollection>[] unitCosmeticEvents, IntKey<CosmeticItem> armyColors, UnitLoadedResultCache resultCache, Action<IntKey`1<UnitType>> onUnitFinishLoading) { }

	private static void LoadUnitAsset_Internal(UnitType unitElement, uint bucket, IntKey<EventCollection>[] unitCosmeticEvents, CosmeticItem armyColors, UnitLoadedResultCache resultCache) { }

	private static void OnEventConfigAssetLoaded(EventConfigAsset eventConfigAsset, CosmeticItem armyColors, uint bucket, Action<List`1<GameObject>> onSubmeshLoaded) { }

	public static void PreloadLocalizedSoundCollectionWithCallback(LocalizedSoundCollectionAccess locAudio, Action<AsyncOperationHandle`1<SoundCollection>> cb) { }

	private static void PreloadLoopContainer(LoopContainer container) { }

	private static void PreloadParallelContainer(ParallelContainer container) { }

	private static void PreloadRandomContainer(RandomContainer container) { }

	private static void PreloadSequenceContainer(SequenceContainer container) { }

	[Extension]
	public static bool TryGetLoadedAsset(AssetReference assetRef, uint bucket, out T loadedAsset) { }

}

