namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Color To Hex", menuName = "Doozy/Bindy/Transformer/Color to Hex", order = -950)]
public class ColorToHexTransformer : ValueTransformer
{
	[SerializeField]
	private bool IncludeHashSymbol; //Field offset: 0x20
	[SerializeField]
	private bool ExcludeAlphaValue; //Field offset: 0x21

	public virtual string description
	{
		 get { } //Length: 49
	}

	public bool excludeAlphaValue
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 637
	}

	public bool includeHashSymbol
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public ColorToHexTransformer() { }

	public virtual string get_description() { }

	public bool get_excludeAlphaValue() { }

	protected virtual Type[] get_fromTypes() { }

	public bool get_includeHashSymbol() { }

	protected virtual Type[] get_toTypes() { }

	public void set_excludeAlphaValue(bool value) { }

	public void set_includeHashSymbol(bool value) { }

	public virtual object Transform(object source, object target) { }

}

