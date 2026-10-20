namespace UnityEngine.Rendering.HighDefinition;

public abstract class VolumeComponentWithQuality : VolumeComponent
{
	[Tooltip("Specifies the quality level to be used for performance relevant parameters.")]
	public ScalableSettingLevelParameter quality; //Field offset: 0x38

	protected VolumeComponentWithQuality() { }

	internal static GlobalLightingQualitySettings GetLightingQualitySettings() { }

	internal static GlobalPostProcessingQualitySettings GetPostProcessingQualitySettings() { }

	protected bool UsesQualitySettings() { }

}

