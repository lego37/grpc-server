namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Currency", menuName = "Doozy/Bindy/Transformer/Currency", order = -950)]
public class CurrencyTransformer : ValueTransformer
{
	internal enum CurrencySymbolPosition
	{
		Before = 0,
		After = 1,
	}

	[SerializeField]
	private CurrencySymbolPosition SymbolPosition; //Field offset: 0x20
	[SerializeField]
	private string CurrencySymbol; //Field offset: 0x28
	[SerializeField]
	private string GroupSeparator; //Field offset: 0x30
	[SerializeField]
	private string DecimalSeparator; //Field offset: 0x38
	[SerializeField]
	private int DecimalDigits; //Field offset: 0x40

	public string currencySymbol
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public int decimalDigits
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

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 806
	}

	public string groupSeparator
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public CurrencySymbolPosition symbolPosition
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public CurrencyTransformer() { }

	public string get_currencySymbol() { }

	public int get_decimalDigits() { }

	public string get_decimalSeparator() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public string get_groupSeparator() { }

	public CurrencySymbolPosition get_symbolPosition() { }

	protected virtual Type[] get_toTypes() { }

	public void set_currencySymbol(string value) { }

	public void set_decimalDigits(int value) { }

	public void set_decimalSeparator(string value) { }

	public void set_groupSeparator(string value) { }

	public void set_symbolPosition(CurrencySymbolPosition value) { }

	public virtual object Transform(object source, object target) { }

}

