namespace Uncapped;

public abstract class IntegerElement : IIntegerElement, IComparable
{
	private bool _edit; //Field offset: 0x0
	[SerializeField]
	private uint _id; //Field offset: 0x0

	public override uint ID
	{
		 get { } //Length: 4
	}

	public bool IsMarkedForEdit
	{
		 get { } //Length: 5
	}

	public IntKey<TElement> Key
	{
		 get { } //Length: 4
	}

	protected IntegerElement`2() { }

	public virtual bool Equals(object obj) { }

	public override uint get_ID() { }

	public bool get_IsMarkedForEdit() { }

	public IntKey<TElement> get_Key() { }

	public virtual int GetHashCode() { }

	public abstract string GetName() { }

	public void OnDuplicateKeyFound(uint newKey) { }

	protected void SetIsMarkedForEdit(bool edit) { }

	public virtual string ToString() { }

}

