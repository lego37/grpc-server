namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Motion Blur", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class MotionBlur : VolumeComponentWithQuality, IPostProcessComponent
{
	[Tooltip("Sets the intensity of the motion blur effect. Acts as a multiplier for velocities.")]
	public MinFloatParameter intensity; //Field offset: 0x40
	[Tooltip("Controls the maximum velocity, in pixels, that HDRP allows for all sources of motion blur except Camera rotation.")]
	public ClampedFloatParameter maximumVelocity; //Field offset: 0x48
	[Tooltip("Controls the minimum velocity, in pixels, that a GameObject must have to contribute to the motion blur effect.")]
	public ClampedFloatParameter minimumVelocity; //Field offset: 0x50
	[AdditionalProperty]
	[Header("Camera Velocity")]
	[Tooltip("If toggled off, the motion caused by the camera is not considered when doing motion blur.")]
	public BoolParameter cameraMotionBlur; //Field offset: 0x58
	[AdditionalProperty]
	[Tooltip("Determine if and how the component of the motion vectors coming from the camera is clamped in a special fashion.")]
	public CameraClampModeParameter specialCameraClampMode; //Field offset: 0x60
	[AdditionalProperty]
	[Tooltip("Sets the maximum length, as a fraction of the screen's full resolution, that the motion vectors resulting from Camera can have.")]
	public ClampedFloatParameter cameraVelocityClamp; //Field offset: 0x68
	[AdditionalProperty]
	[Tooltip("Sets the maximum length, as a fraction of the screen's full resolution, that the motion vectors resulting from Camera can have.")]
	public ClampedFloatParameter cameraTranslationVelocityClamp; //Field offset: 0x70
	[AdditionalProperty]
	[Tooltip("Sets the maximum length, as a fraction of the screen's full resolution, that the motion vectors resulting from Camera rotation can have.")]
	public ClampedFloatParameter cameraRotationVelocityClamp; //Field offset: 0x78
	[AdditionalProperty]
	[Tooltip("Value used for the depth based weighting of samples. Tweak if unwanted leak of background onto foreground or viceversa is detected.")]
	public ClampedFloatParameter depthComparisonExtent; //Field offset: 0x80
	[FormerlySerializedAs("sampleCount")]
	[SerializeField]
	[Tooltip("Sets the maximum number of sample points that HDRP uses to compute motion blur.")]
	private MinIntParameter m_SampleCount; //Field offset: 0x88

	public int sampleCount
	{
		 get { } //Length: 126
		 set { } //Length: 42
	}

	public MotionBlur() { }

	public int get_sampleCount() { }

	public override bool IsActive() { }

	public void set_sampleCount(int value) { }

}

