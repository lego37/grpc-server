namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Substring", menuName = "Doozy/Bindy/Transformer/Uncapped/Substring", order = -950)]
public class SubstringTransformer : ValueTransformer
{
	private static string ExampleValue; //Field offset: 0x0
	[Range(1, 100)]
	[Tooltip("How many characters should we extract (starting from the offset)?")]
	public ushort SubstringLength; //Field offset: 0x20
	[Range(0, 100)]
	[Tooltip("What character index do we start from before we start 'grabbing'?")]
	public ushort StartIndex; //Field offset: 0x22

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

	private static SubstringTransformer() { }

	public SubstringTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	private string GetExampleExtractionText() { }

	public virtual object Transform(object source, object target) { }

}

