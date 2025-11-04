namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Rect to Float", menuName = "Doozy/Bindy/Transformer/Rect to Float", order = -950)]
public class RectToFloatTransformer : ValueTransformer
{
	internal enum RectComponent
	{
		X = 0,
		Y = 1,
		Width = 2,
		Height = 3,
	}

	[SerializeField]
	private RectComponent Component; //Field offset: 0x20
	[SerializeField]
	private int DecimalPlaces; //Field offset: 0x24

	public RectComponent component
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

	public RectToFloatTransformer() { }

	public RectComponent get_component() { }

	public int get_decimalPlaces() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public void set_component(RectComponent value) { }

	public void set_decimalPlaces(int value) { }

	public virtual object Transform(object source, object target) { }

}

