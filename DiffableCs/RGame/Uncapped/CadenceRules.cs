namespace Uncapped;

public class CadenceRules
{
	[Range(0, 10)]
	[SerializeField]
	private int _executionsPerCadence; //Field offset: 0x10
	[Range(0, 120)]
	[SerializeField]
	private float _cadenceTime; //Field offset: 0x14

	public float CadenceTime
	{
		 get { } //Length: 6
	}

	public int ExecutesPerCadence
	{
		 get { } //Length: 112
	}

	public CadenceRules() { }

	public void FromProto(CadenceRules candenceRules) { }

	public float get_CadenceTime() { }

	public int get_ExecutesPerCadence() { }

	public CadenceRules ToProto() { }

}

