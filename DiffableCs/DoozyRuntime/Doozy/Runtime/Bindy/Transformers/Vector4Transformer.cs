namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Vector4", menuName = "Doozy/Bindy/Transformer/Vector4", order = -950)]
public class Vector4Transformer : ValueTransformer
{
	[SerializeField]
	private int DecimalPlaces; //Field offset: 0x20
	[SerializeField]
	private bool RoundX; //Field offset: 0x24
	[SerializeField]
	private bool RoundY; //Field offset: 0x25
	[SerializeField]
	private bool RoundZ; //Field offset: 0x26
	[SerializeField]
	private bool RoundW; //Field offset: 0x27
	[SerializeField]
	private string DisplayFormat; //Field offset: 0x28

	public int decimalPlaces
	{
		 get { } //Length: 4
		 set { } //Length: 13
	}

	public virtual string description
	{
		 get { } //Length: 49
	}

	public string displayFormat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	public bool roundW
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool roundX
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool roundY
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool roundZ
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public Vector4Transformer() { }

	public int get_decimalPlaces() { }

	public virtual string get_description() { }

	public string get_displayFormat() { }

	protected virtual Type[] get_fromTypes() { }

	public bool get_roundW() { }

	public bool get_roundX() { }

	public bool get_roundY() { }

	public bool get_roundZ() { }

	protected virtual Type[] get_toTypes() { }

	public void set_decimalPlaces(int value) { }

	public void set_displayFormat(string value) { }

	public void set_roundW(bool value) { }

	public void set_roundX(bool value) { }

	public void set_roundY(bool value) { }

	public void set_roundZ(bool value) { }

	public virtual object Transform(object source, object target) { }

}

