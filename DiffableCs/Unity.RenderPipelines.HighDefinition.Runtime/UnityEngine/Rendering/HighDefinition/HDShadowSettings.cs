namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Shadowing/Shadows", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class HDShadowSettings : VolumeComponent, ISerializationCallbackReceiver
{
	private Single[] m_CascadeShadowSplits; //Field offset: 0x38
	private Single[] m_CascadeShadowBorders; //Field offset: 0x40
	[SerializeField]
	private bool interCascadeBorders; //Field offset: 0x48
	[Tooltip("Sets the maximum distance HDRP renders shadows for all Light types.")]
	public NoInterpMinFloatParameter maxShadowDistance; //Field offset: 0x50
	[Tooltip("Multiplier for thick transmission.")]
	public ClampedFloatParameter directionalTransmissionMultiplier; //Field offset: 0x58
	[Tooltip("Controls the number of cascades HDRP uses for cascaded shadow maps.")]
	public NoInterpClampedIntParameter cascadeShadowSplitCount; //Field offset: 0x60
	[Tooltip("Sets the position of the first cascade split as a percentage of Max Distance if the parameter is normalized or as the distance from the camera if it's not normalized.")]
	public CascadePartitionSplitParameter cascadeShadowSplit0; //Field offset: 0x68
	[Tooltip("Sets the position of the second cascade split as a percentage of Max Distance if the parameter is normalized or as the distance from the camera if it's not normalized.")]
	public CascadePartitionSplitParameter cascadeShadowSplit1; //Field offset: 0x70
	[Tooltip("Sets the position of the third cascade split as a percentage of Max Distance if the parameter is normalized or as the distance from the camera if it's not normalized.")]
	public CascadePartitionSplitParameter cascadeShadowSplit2; //Field offset: 0x78
	[Tooltip("Sets the border size between the first and second cascade split.")]
	public CascadeEndBorderParameter cascadeShadowBorder0; //Field offset: 0x80
	[Tooltip("Sets the border size between the second and third cascade split.")]
	public CascadeEndBorderParameter cascadeShadowBorder1; //Field offset: 0x88
	[Tooltip("Sets the border size between the third and last cascade split.")]
	public CascadeEndBorderParameter cascadeShadowBorder2; //Field offset: 0x90
	[Tooltip("Sets the border size at the end of the last cascade split.")]
	public CascadeEndBorderParameter cascadeShadowBorder3; //Field offset: 0x98

	public Single[] cascadeShadowBorders
	{
		 get { } //Length: 925
	}

	public Single[] cascadeShadowSplits
	{
		 get { } //Length: 187
	}

	private HDShadowSettings() { }

	public Single[] get_cascadeShadowBorders() { }

	public Single[] get_cascadeShadowSplits() { }

	internal void InitNormalized(bool normalized) { }

	internal float InterCascadeToSqRangeBorder(float interCascadeBorder, float prevCascadeRelRange, float cascadeRelRange) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	internal float SqRangeBorderToInterCascade(float sqRangeBorder, float prevCascadeRelRange, float cascadeRelRange) { }

}

