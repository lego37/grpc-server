namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Float to Vector2", menuName = "Doozy/Bindy/Transformer/Float to Vector2", order = -950)]
public class FloatToVector2Transformer : ValueTransformer
{
	[SerializeField]
	private bool SetX; //Field offset: 0x20
	[SerializeField]
	private bool SetY; //Field offset: 0x21

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	public bool setX
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool setY
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 468
	}

	public FloatToVector2Transformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public bool get_setX() { }

	public bool get_setY() { }

	protected virtual Type[] get_toTypes() { }

	public void set_setX(bool value) { }

	public void set_setY(bool value) { }

	public virtual object Transform(object source, object target) { }

}

