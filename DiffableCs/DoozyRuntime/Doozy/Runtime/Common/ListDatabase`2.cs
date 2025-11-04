namespace Doozy.Runtime.Common;

public class ListDatabase : IListDatabase<TKey, TValue>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public ListDatabase<TKey, TValue> <>4__this; //Field offset: 0x0
		public TValue value; //Field offset: 0x0

		public <>c__DisplayClass15_0() { }

		internal bool <ContainsValue>b__0(TKey key) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public ListDatabase<TKey, TValue> <>4__this; //Field offset: 0x0
		public TValue value; //Field offset: 0x0
		public Func<TKey, Boolean> <>9__0; //Field offset: 0x0

		public <>c__DisplayClass22_0() { }

		internal bool <Remove>b__0(TKey key) { }

	}

	private readonly Type m_keyType; //Field offset: 0x0
	private readonly Type m_valueType; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Dictionary<TKey, List`1<TValue>> <Database>k__BackingField; //Field offset: 0x0

	public Dictionary<TKey, List`1<TValue>> Database
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KeyCollection<TKey, List<TValue>> Keys
	{
		 get { } //Length: 42
	}

	public ValueCollection<TKey, List<TValue>> Values
	{
		 get { } //Length: 42
	}

	public ListDatabase`2() { }

	public override void Add(TKey key) { }

	public override void Add(TKey key, TValue value) { }

	public override void Clear() { }

	public override bool ContainsKey(TKey key) { }

	public override bool ContainsValue(TKey key, TValue value) { }

	public override bool ContainsValue(TValue value) { }

	public override int CountKeys() { }

	public override int CountValues(TKey key) { }

	[CompilerGenerated]
	public Dictionary<TKey, List`1<TValue>> get_Database() { }

	public KeyCollection<TKey, List<TValue>> get_Keys() { }

	public ValueCollection<TKey, List<TValue>> get_Values() { }

	public override List<TKey> GetKeys() { }

	public override List<TValue> GetValues(TKey key) { }

	public override void Remove(TKey key) { }

	public override void Remove(TKey key, TValue value, bool deleteEmptyKey = true) { }

	public override void Remove(TValue value, bool deleteEmptyKey = true) { }

	public override void Validate(bool deleteEmptyKeys = true) { }

}

