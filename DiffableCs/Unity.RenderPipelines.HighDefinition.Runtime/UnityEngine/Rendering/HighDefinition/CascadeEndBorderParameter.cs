namespace UnityEngine.Rendering.HighDefinition;

public class CascadeEndBorderParameter : VolumeParameter<Single>
{
	internal bool normalized; //Field offset: 0x20
	private CascadePartitionSplitParameter min; //Field offset: 0x28
	private CascadePartitionSplitParameter max; //Field offset: 0x30
	private NoInterpMinFloatParameter maxDistance; //Field offset: 0x38
	private NoInterpClampedIntParameter cascadeCounts; //Field offset: 0x40
	private int minCascadeToAppears; //Field offset: 0x48

	internal float representationDistance
	{
		internal get { } //Length: 190
	}

	public virtual float value
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public CascadeEndBorderParameter(float value, bool normalized = false, bool overrideState = false) { }

	internal float get_representationDistance() { }

	public virtual float get_value() { }

	internal void Init(NoInterpClampedIntParameter cascadeCounts, int minCascadeToAppears, NoInterpMinFloatParameter maxDistance, CascadePartitionSplitParameter min, CascadePartitionSplitParameter max) { }

	public virtual void set_value(float value) { }

}

