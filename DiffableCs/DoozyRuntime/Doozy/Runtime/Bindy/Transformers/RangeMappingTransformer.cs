namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Range Mapping", menuName = "Doozy/Bindy/Transformer/Range Mapping", order = -950)]
public class RangeMappingTransformer : ValueTransformer
{
	[SerializeField]
	private float InputMin; //Field offset: 0x20
	[SerializeField]
	private float InputMax; //Field offset: 0x24
	[SerializeField]
	private float OutputMin; //Field offset: 0x28
	[SerializeField]
	private float OutputMax; //Field offset: 0x2C
	[SerializeField]
	private int DecimalPlaces; //Field offset: 0x30

	public int decimalPlaces
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 637
	}

	public float inputMax
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float inputMin
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float outputMax
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float outputMin
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public RangeMappingTransformer() { }

	public int get_decimalPlaces() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public float get_inputMax() { }

	public float get_inputMin() { }

	public float get_outputMax() { }

	public float get_outputMin() { }

	protected virtual Type[] get_toTypes() { }

	public void set_decimalPlaces(int value) { }

	public void set_inputMax(float value) { }

	public void set_inputMin(float value) { }

	public void set_outputMax(float value) { }

	public void set_outputMin(float value) { }

	public virtual object Transform(object source, object target) { }

}

