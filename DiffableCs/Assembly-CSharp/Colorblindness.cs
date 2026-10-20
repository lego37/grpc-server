//Type is in global namespace

[VolumeComponentMenu("Post-processing/Custom/Colorblindness")]
public sealed class Colorblindness : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	internal enum colorblindness_Types
	{
		Protanopia = 0,
		Deuteranopia = 1,
		Tritanopia = 2,
		MonoChromatism = 3,
		Achromatopsia = 4,
	}

	internal sealed class colorblindness_Types_Parameter : VolumeParameter<colorblindness_Types>
	{

		public colorblindness_Types_Parameter(colorblindness_Types value, bool overrideState = false) { }

	}

	private const string kShaderName = "HDRPSamples/ColorblindFilter"; //Field offset: 0x0
	[Tooltip("Controls the intensity of the effect.")]
	public ClampedFloatParameter intensity; //Field offset: 0x48
	public colorblindness_Types_Parameter Type; //Field offset: 0x50
	private Material m_Material; //Field offset: 0x58

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public Colorblindness() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

