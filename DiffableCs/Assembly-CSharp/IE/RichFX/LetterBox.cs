namespace IE.RichFX;

[VolumeComponentMenu("Rich FX/Others/Letter Box")]
public sealed class LetterBox : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	internal sealed class AspectRatioParameter : VolumeParameter<AspectRatioType>
	{

		public AspectRatioParameter() { }

	}

	internal enum AspectRatioType
	{
		OneOne = 0,
		FiveFour = 1,
		FourThree = 2,
		ThreeTwo = 3,
		SixteenNine = 4,
		SixteenTen = 5,
		TwentyOneNine = 6,
		Custom = 7,
	}

	public BoolParameter enabled; //Field offset: 0x48
	public ColorParameter color; //Field offset: 0x50
	public AspectRatioParameter aspectRatioType; //Field offset: 0x58
	public FloatParameter customAspect; //Field offset: 0x60
	private Material m_Material; //Field offset: 0x68
	private float aspect; //Field offset: 0x70

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public LetterBox() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public virtual void Setup() { }

}

