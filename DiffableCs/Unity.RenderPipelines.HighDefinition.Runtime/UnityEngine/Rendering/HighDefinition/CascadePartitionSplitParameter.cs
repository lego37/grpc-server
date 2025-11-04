namespace UnityEngine.Rendering.HighDefinition;

public class CascadePartitionSplitParameter : VolumeParameter<Single>
{
	private NoInterpMinFloatParameter maxDistance; //Field offset: 0x20
	internal bool normalized; //Field offset: 0x28
	private CascadePartitionSplitParameter previous; //Field offset: 0x30
	private CascadePartitionSplitParameter next; //Field offset: 0x38
	private NoInterpClampedIntParameter cascadeCounts; //Field offset: 0x40
	private int minCascadeToAppears; //Field offset: 0x48

	internal float max
	{
		internal get { } //Length: 95
	}

	internal float min
	{
		internal get { } //Length: 33
	}

	internal float representationDistance
	{
		internal get { } //Length: 42
	}

	public virtual float value
	{
		 get { } //Length: 6
		 set { } //Length: 173
	}

	public CascadePartitionSplitParameter(float value, bool normalized = false, bool overrideState = false) { }

	internal float get_max() { }

	internal float get_min() { }

	internal float get_representationDistance() { }

	public virtual float get_value() { }

	internal void Init(NoInterpClampedIntParameter cascadeCounts, int minCascadeToAppears, NoInterpMinFloatParameter maxDistance, CascadePartitionSplitParameter previous, CascadePartitionSplitParameter next) { }

	public virtual void set_value(float value) { }

}

