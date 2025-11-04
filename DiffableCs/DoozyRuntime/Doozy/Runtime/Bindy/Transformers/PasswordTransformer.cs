namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Password", menuName = "Doozy/Bindy/Transformer/Password", order = -950)]
public class PasswordTransformer : ValueTransformer
{
	[SerializeField]
	private char MaskCharacter; //Field offset: 0x20
	[SerializeField]
	private int VisibleCharacters; //Field offset: 0x24

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	public char maskCharacter
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public int visibleCharacters
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public PasswordTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public char get_maskCharacter() { }

	protected virtual Type[] get_toTypes() { }

	public int get_visibleCharacters() { }

	public void set_maskCharacter(char value) { }

	public void set_visibleCharacters(int value) { }

	public virtual object Transform(object source, object target) { }

}

