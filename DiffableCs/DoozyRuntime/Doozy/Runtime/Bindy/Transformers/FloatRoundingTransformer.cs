namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Float Rounding", menuName = "Doozy/Bindy/Transformer/Float Rounding", order = -950)]
public class FloatRoundingTransformer : ValueTransformer
{
	[SerializeField]
	private int DecimalPlaces; //Field offset: 0x20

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
		 get { } //Length: 468
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 468
	}

	public FloatRoundingTransformer() { }

	public int get_decimalPlaces() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public void set_decimalPlaces(int value) { }

	public virtual object Transform(object source, object target) { }

}

