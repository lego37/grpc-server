namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Vector3 to Float", menuName = "Doozy/Bindy/Transformer/Vector3 to Float", order = -950)]
public class Vector3ToFloatTransformer : ValueTransformer
{
	[SerializeField]
	private Axis3D Axis; //Field offset: 0x20
	[SerializeField]
	private int DecimalPlaces; //Field offset: 0x24

	public Axis3D axis
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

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
		 get { } //Length: 284
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public Vector3ToFloatTransformer() { }

	public Axis3D get_axis() { }

	public int get_decimalPlaces() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public void set_axis(Axis3D value) { }

	public void set_decimalPlaces(int value) { }

	public virtual object Transform(object source, object target) { }

}

