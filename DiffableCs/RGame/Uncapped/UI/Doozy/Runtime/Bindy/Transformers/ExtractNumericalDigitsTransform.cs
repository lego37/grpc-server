namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "ExtractNumericalDigits", menuName = "Doozy/Bindy/Transformer/Uncapped/ExtractNumericalDigits", order = -950)]
public class ExtractNumericalDigitsTransform : ValueTransformer
{
	private static ulong ExampleValue; //Field offset: 0x0
	[Range(1, 20)]
	[Tooltip("How many digits should we extract/substring (starting from the place value offset)?")]
	public ushort DigitsToExtract; //Field offset: 0x20
	[Range(0, 19)]
	[Tooltip("What 'place value' (e.g. 0 => ones, 1 => tens, 2 => hundreds, 3 => thousands...) should we begin 'grabbing from'?")]
	public ushort PlaceValue; //Field offset: 0x22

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

	private static ExtractNumericalDigitsTransform() { }

	public ExtractNumericalDigitsTransform() { }

	public static ulong ExtractDigits(ulong value, ushort extractCount, ushort placeValueOffset) { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	private string GetExampleExtractionText() { }

	public virtual object Transform(object source, object target) { }

}

