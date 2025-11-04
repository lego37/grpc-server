namespace UnityEngine.Rendering.HighDefinition;

[SkyUniqueID(2)]
[VolumeComponentMenu("Sky/Procedural Sky")]
public class ProceduralSky : SkySettings
{
	[Tooltip("Sets the size modifier of the sun disk.")]
	public ClampedFloatParameter sunSize; //Field offset: 0x88
	[Tooltip("Sets the size convergence of the sun, smaller values make the sun appear larger.")]
	public ClampedFloatParameter sunSizeConvergence; //Field offset: 0x90
	[Tooltip("Sets the density of the atmosphere.")]
	public ClampedFloatParameter atmosphereThickness; //Field offset: 0x98
	[Tooltip("Sets the color of the sky.")]
	public ColorParameter skyTint; //Field offset: 0xA0
	[Tooltip("Sets the color of the ground, the area below the horizon.")]
	public ColorParameter groundColor; //Field offset: 0xA8
	[Tooltip("When enabled, HDRP displays the sun disk.")]
	public BoolParameter enableSunDisk; //Field offset: 0xB0

	public ProceduralSky() { }

	public virtual int GetHashCode() { }

	public virtual Type GetSkyRendererType() { }

}

