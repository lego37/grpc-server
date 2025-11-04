namespace Uncapped;

[DisplayName("Material Swap")]
public class MaterialSwapEventConfig : UnitEventData
{
	internal class FactionConfig
	{
		public IntKey<FactionType> Faction; //Field offset: 0x10
		public TransformMaterialSwap[] MaterialSwaps; //Field offset: 0x18

		public FactionConfig() { }

	}

	internal class TransformMaterialSwap
	{
		[FilterByLocalPrefab]
		[Tooltip("Leave empty to apply to all renderers without a TransformLabel")]
		public IntKey<TransformLabel> TransformLabel; //Field offset: 0x10
		public AssetReferenceT<Material> MaterialReference; //Field offset: 0x18

		public TransformMaterialSwap() { }

	}

	public FactionConfig[] FactionConfigs; //Field offset: 0x18

	public MaterialSwapEventConfig() { }

	public virtual void Trigger(EventContext eventContext) { }

}

