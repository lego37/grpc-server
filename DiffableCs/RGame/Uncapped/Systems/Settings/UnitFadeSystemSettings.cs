namespace Uncapped.Systems.Settings;

public class UnitFadeSystemSettings
{
	public IntKey<PresentationLabel> UnitInFogLabel; //Field offset: 0x10
	public float FadeFactorDecayPerSimFrame; //Field offset: 0x14
	public IntKey<MaterialPropertyName> FogFadeOutShaderProperty; //Field offset: 0x18

	public UnitFadeSystemSettings() { }

}

