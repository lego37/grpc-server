namespace UnityEngine.Rendering.HighDefinition;

[Obsolete("For data migration")]
internal class ObsoleteLightLoopSettings
{
	public ObsoleteLightLoopSettingsOverrides overrides; //Field offset: 0x10
	[FormerlySerializedAs("enableTileAndCluster")]
	public bool enableDeferredTileAndCluster; //Field offset: 0x14
	public bool enableComputeLightEvaluation; //Field offset: 0x15
	public bool enableComputeLightVariants; //Field offset: 0x16
	public bool enableComputeMaterialVariants; //Field offset: 0x17
	public bool enableFptlForForwardOpaque; //Field offset: 0x18
	public bool enableBigTilePrepass; //Field offset: 0x19
	public bool isFptlEnabled; //Field offset: 0x1A

	public ObsoleteLightLoopSettings() { }

}

