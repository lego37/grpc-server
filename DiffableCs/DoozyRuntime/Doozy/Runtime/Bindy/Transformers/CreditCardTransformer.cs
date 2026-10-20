namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Credit Card", menuName = "Doozy/Bindy/Transformer/Credit Card", order = -950)]
public class CreditCardTransformer : ValueTransformer
{
	private enum CreditCardFormat
	{
		FourGroupsOfFour = 0,
		TwoGroupsOfSix = 1,
		FourGroupsOfFive = 2,
	}

	private enum CreditCardType
	{
		Unknown = 0,
		Amex = 1,
		Discover = 2,
		Mastercard = 3,
		Visa = 4,
		DinersClub = 5,
		JCB = 6,
		Maestro = 7,
		UnionPay = 8,
	}

	[CompilerGenerated]
	private CreditCardType <cardType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private CreditCardFormat <cardFormat>k__BackingField; //Field offset: 0x24

	private CreditCardFormat cardFormat
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private CreditCardType cardType
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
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

	public CreditCardTransformer() { }

	private static string FormatCardNumber(string input, CreditCardFormat format) { }

	[CompilerGenerated]
	private CreditCardFormat get_cardFormat() { }

	[CompilerGenerated]
	private CreditCardType get_cardType() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	private static CreditCardType GetCardType(string input) { }

	private static CreditCardFormat GetFormat(CreditCardType cardType) { }

	[CompilerGenerated]
	private void set_cardFormat(CreditCardFormat value) { }

	[CompilerGenerated]
	private void set_cardType(CreditCardType value) { }

	public virtual object Transform(object source, object target) { }

}

