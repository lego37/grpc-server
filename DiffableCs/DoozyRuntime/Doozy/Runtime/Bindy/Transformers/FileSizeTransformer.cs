namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "File Size", menuName = "Doozy/Bindy/Transformer/File Size", order = -950)]
public class FileSizeTransformer : ValueTransformer
{
	[SerializeField]
	private int UnitSize; //Field offset: 0x20
	[SerializeField]
	private String[] UnitSuffixes; //Field offset: 0x28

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

	public int unitSize
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public String[] unitSuffixes
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public FileSizeTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public int get_unitSize() { }

	public String[] get_unitSuffixes() { }

	public void set_unitSize(int value) { }

	public void set_unitSuffixes(String[] value) { }

	public virtual object Transform(object source, object target) { }

}

