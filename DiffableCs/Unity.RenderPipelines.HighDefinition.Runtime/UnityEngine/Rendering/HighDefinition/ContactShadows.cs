namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Shadowing/Contact Shadows", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class ContactShadows : VolumeComponentWithQuality
{
	public BoolParameter enable; //Field offset: 0x40
	public ClampedFloatParameter length; //Field offset: 0x48
	public ClampedFloatParameter opacity; //Field offset: 0x50
	public ClampedFloatParameter distanceScaleFactor; //Field offset: 0x58
	public MinFloatParameter maxDistance; //Field offset: 0x60
	public MinFloatParameter minDistance; //Field offset: 0x68
	public MinFloatParameter fadeDistance; //Field offset: 0x70
	public MinFloatParameter fadeInDistance; //Field offset: 0x78
	public ClampedFloatParameter rayBias; //Field offset: 0x80
	public ClampedFloatParameter thicknessScale; //Field offset: 0x88
	[FormerlySerializedAs("sampleCount")]
	[SerializeField]
	private NoInterpClampedIntParameter m_SampleCount; //Field offset: 0x90

	public int sampleCount
	{
		 get { } //Length: 135
		 set { } //Length: 42
	}

	private ContactShadows() { }

	public int get_sampleCount() { }

	public void set_sampleCount(int value) { }

}

