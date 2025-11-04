namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Percent", menuName = "Doozy/Bindy/Transformer/Percent", order = -950)]
public class PercentTransformer : ValueTransformer
{
	internal enum Mode
	{
		ValueToPercent = 0,
		PercentToValue = 1,
	}

	[SerializeField]
	private Mode FormatMode; //Field offset: 0x20
	[SerializeField]
	private string PercentSymbol; //Field offset: 0x28
	[SerializeField]
	private bool AppendPercentSymbol; //Field offset: 0x30
	[SerializeField]
	private string NegativeSymbol; //Field offset: 0x38
	[SerializeField]
	private bool AllowNegativePercentages; //Field offset: 0x40
	[SerializeField]
	private float MinPercentValue; //Field offset: 0x44
	[SerializeField]
	private float MaxPercentValue; //Field offset: 0x48
	[SerializeField]
	private bool UseMinMaxPercentValues; //Field offset: 0x4C
	[SerializeField]
	private bool RoundToNearest; //Field offset: 0x4D
	[SerializeField]
	private string DecimalSeparator; //Field offset: 0x50
	[SerializeField]
	private int DecimalPlaces; //Field offset: 0x58
	[SerializeField]
	private string FormatString; //Field offset: 0x60
	[SerializeField]
	private bool UseFormatString; //Field offset: 0x68

	public bool allowNegativePercentages
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool appendPercentSymbol
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int decimalPlaces
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public string decimalSeparator
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public virtual string description
	{
		 get { } //Length: 49
	}

	public Mode formatMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public string formatString
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 806
	}

	public float maxPercentValue
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float minPercentValue
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public string negativeSymbol
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string percentSymbol
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public bool roundToNearest
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public bool useFormatString
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool useMinMaxPercentValues
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public PercentTransformer() { }

	public bool get_allowNegativePercentages() { }

	public bool get_appendPercentSymbol() { }

	public int get_decimalPlaces() { }

	public string get_decimalSeparator() { }

	public virtual string get_description() { }

	public Mode get_formatMode() { }

	public string get_formatString() { }

	protected virtual Type[] get_fromTypes() { }

	public float get_maxPercentValue() { }

	public float get_minPercentValue() { }

	public string get_negativeSymbol() { }

	public string get_percentSymbol() { }

	public bool get_roundToNearest() { }

	protected virtual Type[] get_toTypes() { }

	public bool get_useFormatString() { }

	public bool get_useMinMaxPercentValues() { }

	public void set_allowNegativePercentages(bool value) { }

	public void set_appendPercentSymbol(bool value) { }

	public void set_decimalPlaces(int value) { }

	public void set_decimalSeparator(string value) { }

	public void set_formatMode(Mode value) { }

	public void set_formatString(string value) { }

	public void set_maxPercentValue(float value) { }

	public void set_minPercentValue(float value) { }

	public void set_negativeSymbol(string value) { }

	public void set_percentSymbol(string value) { }

	public void set_roundToNearest(bool value) { }

	public void set_useFormatString(bool value) { }

	public void set_useMinMaxPercentValues(bool value) { }

	public virtual object Transform(object source, object target) { }

}

