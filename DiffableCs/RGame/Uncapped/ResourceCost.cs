namespace Uncapped;

public class ResourceCost
{
	public const int PrimaryResourceMax = 10000; //Field offset: 0x0
	public const int SecondaryResourceMax = 10000; //Field offset: 0x0
	[FormerlySerializedAs("healthPercent")]
	[SerializeField]
	private float _healthPercent; //Field offset: 0x10
	[FormerlySerializedAs("primaryResource")]
	[SerializeField]
	private int _primaryResource; //Field offset: 0x14
	[FormerlySerializedAs("secondaryResource")]
	[SerializeField]
	private int _secondaryResource; //Field offset: 0x18

	public float HealthPercent
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public int PrimaryResource
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int SecondaryResource
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public ResourceCost() { }

	[CompilerGenerated]
	internal static long <ToProto>g__GetProtoCastedResourceCost|14_0(int resource, int max) { }

	public void FromProto(ResourceCost resourceCost) { }

	public float get_HealthPercent() { }

	public int get_PrimaryResource() { }

	public int get_SecondaryResource() { }

	public void set_HealthPercent(float value) { }

	public void set_PrimaryResource(int value) { }

	public void set_SecondaryResource(int value) { }

	public ResourceCost ToProto() { }

}

