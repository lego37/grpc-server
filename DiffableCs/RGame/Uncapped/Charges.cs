namespace Uncapped;

public class Charges
{
	[Range(0, 10)]
	[SerializeField]
	private int _maxNumberOfCharges; //Field offset: 0x10
	[Range(0, 10)]
	[SerializeField]
	private int _startingNumberOfCharges; //Field offset: 0x14
	[Range(0, 1000)]
	[SerializeField]
	[Tooltip("Amount of time, in seconds, to recharge a valid spawn. If the pool is empty, this is the rate that units can be spawned.")]
	private float _chargeCooldownTime; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Whether or not the max lifetime re-charges limit is used (otherwise it is unlimmited)")]
	private bool _useLifetimeLimit; //Field offset: 0x1C
	[Range(0, 1000)]
	[SerializeField]
	[Tooltip("Maximum number of times charges will be replenished through the owner lifetime.")]
	private int _lifetimeRecharges; //Field offset: 0x20

	public float ChargeCooldownTime
	{
		 get { } //Length: 6
	}

	public int LifetimeRecharges
	{
		 get { } //Length: 4
	}

	public int MaxNumberOfCharges
	{
		 get { } //Length: 112
	}

	public int StartingNumberOfCharges
	{
		 get { } //Length: 4
	}

	public bool UseLifetimeLimit
	{
		 get { } //Length: 5
	}

	public Charges() { }

	public void FromProto(Charges charges) { }

	public float get_ChargeCooldownTime() { }

	public int get_LifetimeRecharges() { }

	public int get_MaxNumberOfCharges() { }

	public int get_StartingNumberOfCharges() { }

	public bool get_UseLifetimeLimit() { }

	private bool LessThanMaxCharges() { }

	public Charges ToProto() { }

}

