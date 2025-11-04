namespace Uncapped;

public abstract class IntTable : ScriptableObject, IIntTable
{
	public const string InvalidName = "INVALID_SELECTION"; //Field offset: 0x0
	public const string InvalidNameID0 = "0 - INVALID_SELECTION"; //Field offset: 0x0
	private Dictionary<UInt32, TElement> _fastLookUp; //Field offset: 0x0
	[SerializeField]
	protected TElement[] _elements; //Field offset: 0x0

	public TElement[] Elements
	{
		 get { } //Length: 5
	}

	public override string FirstElementName
	{
		 get { } //Length: 49
	}

	public override bool HasCustomKey
	{
		 get { } //Length: 3
	}

	protected override bool ReplacePrimaryElementTableListDisplay
	{
		 get { } //Length: 3
	}

	private override IIntegerElement[] Uncapped.IIntTable.Elements
	{
		private get { } //Length: 5
	}

	private override Type Uncapped.IIntTable.ElementType
	{
		private get { } //Length: 169
	}

	private override Type Uncapped.IIntTable.TableType
	{
		private get { } //Length: 169
	}

	protected IntTable`2() { }

	public override bool Contains(uint id) { }

	public TElement[] get_Elements() { }

	public override string get_FirstElementName() { }

	public override bool get_HasCustomKey() { }

	protected override bool get_ReplacePrimaryElementTableListDisplay() { }

	public TElement GetElementByID(uint id) { }

	public uint GetMaxId(TElement excludeElement = null) { }

	private void LazyEnsureFastLookup() { }

	public override void RebuildFastLookup() { }

	public bool TryFindFirstIdMatching(Predicate<TElement> elementMatcher, out uint foundId) { }

	private override IIntegerElement[] Uncapped.IIntTable.get_Elements() { }

	private override Type Uncapped.IIntTable.get_ElementType() { }

	private override Type Uncapped.IIntTable.get_TableType() { }

	private override IIntegerElement Uncapped.IIntTable.GetElementByID(uint id) { }

}

