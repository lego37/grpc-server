namespace Uncapped;

public class MaterialPropertyEffectComponent : MonoBehaviour, IInjectGameDependencies, IInjectEventOwner, IReleaseHandler, IArmyColorsHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public ActiveRendererMaterialState activeRendererState; //Field offset: 0x10
		public MaterialPropertyEffectComponent <>4__this; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_1
	{
		public AssetReferenceT<Material> currentRequestedMaterialAsset; //Field offset: 0x10
		public <>c__DisplayClass19_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass19_1() { }

		internal void <ChangeMaterials>b__0(AsyncOperationHandle<Material> handle) { }

	}

	private class ActiveRendererMaterialState
	{
		[CompilerGenerated]
		private readonly Renderer <Renderer>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly Material <DefaultSharedMaterial>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly IntKey<TransformLabel> <TransformLabel>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private Material <CurrentSharedMaterial>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private PoolObject<Material> <CurrentMaterialInstance>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private AssetReferenceT<Material> <LastRequestedMaterialAsset>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		private CosmeticArmyColors <PreviousArmyColors>k__BackingField; //Field offset: 0x48

		public private PoolObject<Material> CurrentMaterialInstance
		{
			[CompilerGenerated]
			 get { } //Length: 11
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private Material CurrentSharedMaterial
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public Material DefaultSharedMaterial
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public AssetReferenceT<Material> LastRequestedMaterialAsset
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public CosmeticArmyColors PreviousArmyColors
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public Renderer Renderer
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public IntKey<TransformLabel> TransformLabel
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public ActiveRendererMaterialState(Renderer renderer) { }

		[CompilerGenerated]
		public PoolObject<Material> get_CurrentMaterialInstance() { }

		[CompilerGenerated]
		public Material get_CurrentSharedMaterial() { }

		[CompilerGenerated]
		public Material get_DefaultSharedMaterial() { }

		[CompilerGenerated]
		public AssetReferenceT<Material> get_LastRequestedMaterialAsset() { }

		[CompilerGenerated]
		public CosmeticArmyColors get_PreviousArmyColors() { }

		[CompilerGenerated]
		public Renderer get_Renderer() { }

		[CompilerGenerated]
		public IntKey<TransformLabel> get_TransformLabel() { }

		public Material InstanceMaterial(SharedMaterialInstanceCollectionOwner sharedMaterialInstanceOwner) { }

		public void ResetToSharedMaterial(SharedMaterialInstanceCollectionOwner sharedMaterialInstanceOwner) { }

		[CompilerGenerated]
		private void set_CurrentMaterialInstance(PoolObject<Material> value) { }

		[CompilerGenerated]
		private void set_CurrentSharedMaterial(Material value) { }

		[CompilerGenerated]
		public void set_LastRequestedMaterialAsset(AssetReferenceT<Material> value) { }

		[CompilerGenerated]
		public void set_PreviousArmyColors(CosmeticArmyColors value) { }

		public void UpdateCurrentMaterial(Material newSharedMaterial, PoolObject<Material> newMaterialInstance) { }

	}

	private static MaterialPropertyType[] MaterialPropertyTypes; //Field offset: 0x0
	[CompilerGenerated]
	private IReadOnlyList<Renderer> <ActiveRenderers>k__BackingField; //Field offset: 0x20
	private ActiveRendererMaterialState[] _activeRenderersState; //Field offset: 0x28
	private Dictionary<Int32, MaterialPropertyType> _modifiedShaderProperties; //Field offset: 0x30
	private IEventOwner _eventOwner; //Field offset: 0x38
	private SignalRouter _signalRouter; //Field offset: 0x40
	private SharedMaterialInstanceCollectionOwner _sharedMaterialInstanceOwner; //Field offset: 0x48
	private IMaterialInstancePool _materialInstancePool; //Field offset: 0x50

	public private IReadOnlyList<Renderer> ActiveRenderers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private static MaterialPropertyEffectComponent() { }

	public MaterialPropertyEffectComponent() { }

	[CompilerGenerated]
	private bool <BuildLocalDataCache>b__14_0(Renderer x) { }

	public void ApplyMaterialProperty(PlaybackData playback) { }

	public void AssignCustomMaterials(CustomMaterialSwap[] customMaterialSwaps, HashSet<String> excludeMaterialPropertySet) { }

	public void BuildLocalDataCache() { }

	public void ChangeMaterials(TransformMaterialSwap[] materialSwaps) { }

	private void ChangeRendererMaterial(ActiveRendererMaterialState activeRendererState, Material newSharedMaterial) { }

	private void CopyCustomShaderProperties(Material sourceMaterial, Material targetMaterial, HashSet<String> excludeMaterialPropertySet) { }

	private void CopyMaterialProperty(Material sourceMaterial, Material targetMaterial, int propertyId, MaterialPropertyType propertyType) { }

	[CompilerGenerated]
	public IReadOnlyList<Renderer> get_ActiveRenderers() { }

	public void ResetShaderParams() { }

	public void ResetToDefaultMaterials() { }

	public void ResetToSharedMaterial() { }

	[CompilerGenerated]
	private void set_ActiveRenderers(IReadOnlyList<Renderer> value) { }

	public void SetColorMaterialShaderParam(IntKey<MaterialPropertyName> materialPropertyKey, Color value) { }

	private void SetColorMaterialShaderParam(int propertyId, Color value) { }

	public override void SetCosmeticArmyColors(IntKey<CosmeticItem> armyColorsKey) { }

	public void SetFloatMaterialShaderParam(IntKey<MaterialPropertyName> materialPropertyKey, float value) { }

	private void SetFloatMaterialShaderParam(int propertyId, float value) { }

	public void StopMaterialProperty(MaterialPropertyTweenDefinition materialProperty) { }

	private override void Uncapped.IInjectEventOwner.Inject(IEventOwner eventOwner) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

