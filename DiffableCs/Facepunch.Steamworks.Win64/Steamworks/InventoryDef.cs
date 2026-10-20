namespace Steamworks;

public class InventoryDef : IEquatable<InventoryDef>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InventoryDef, InventoryRecipe[]> <>9__44_0; //Field offset: 0x8
		public static Func<InventoryRecipe[], Boolean> <>9__44_1; //Field offset: 0x10
		public static Func<InventoryRecipe[], IEnumerable`1<InventoryRecipe>> <>9__44_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal InventoryRecipe[] <GetRecipesContainingThis>b__44_0(InventoryDef x) { }

		internal bool <GetRecipesContainingThis>b__44_1(InventoryRecipe[] x) { }

		internal IEnumerable<InventoryRecipe> <GetRecipesContainingThis>b__44_2(InventoryRecipe[] x) { }

	}

	[CompilerGenerated]
	private sealed class <get_Properties>d__34 : IEnumerable<KeyValuePair`2<String, String>>, IEnumerable, IEnumerator<KeyValuePair`2<String, String>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<String, String> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public InventoryDef <>4__this; //Field offset: 0x30
		private String[] <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40

		private override KeyValuePair<String, String> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 74
		}

		[DebuggerHidden]
		public <get_Properties>d__34(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<KeyValuePair`2<String, String>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.String>>.GetEnumerator() { }

		[DebuggerHidden]
		private override KeyValuePair<String, String> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal InventoryDefId _id; //Field offset: 0x10
	internal Dictionary<String, String> _properties; //Field offset: 0x18
	private InventoryRecipe[] _recContaining; //Field offset: 0x20

	public DateTime Created
	{
		 get { } //Length: 86
	}

	public string Description
	{
		 get { } //Length: 65
	}

	public string ExchangeSchema
	{
		 get { } //Length: 65
	}

	public string IconUrl
	{
		 get { } //Length: 65
	}

	public string IconUrlLarge
	{
		 get { } //Length: 65
	}

	public int Id
	{
		 get { } //Length: 112
	}

	public bool IsGenerator
	{
		 get { } //Length: 167
	}

	public int LocalBasePrice
	{
		 get { } //Length: 200
	}

	public string LocalBasePriceFormatted
	{
		 get { } //Length: 167
	}

	public int LocalPrice
	{
		 get { } //Length: 200
	}

	public string LocalPriceFormatted
	{
		 get { } //Length: 167
	}

	public bool Marketable
	{
		 get { } //Length: 133
	}

	public DateTime Modified
	{
		 get { } //Length: 86
	}

	public string Name
	{
		 get { } //Length: 65
	}

	public string PriceCategory
	{
		 get { } //Length: 65
	}

	public IEnumerable<KeyValuePair`2<String, String>> Properties
	{
		[IteratorStateMachine(typeof(<get_Properties>d__34))]
		 get { } //Length: 175
	}

	public bool Tradable
	{
		 get { } //Length: 133
	}

	public string Type
	{
		 get { } //Length: 65
	}

	public InventoryDef(InventoryDefId defId) { }

	[CompilerGenerated]
	private InventoryRecipe <GetRecipes>b__21_0(string x) { }

	[CompilerGenerated]
	private bool <GetRecipesContainingThis>b__44_3(InventoryRecipe x) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(InventoryDef p) { }

	public DateTime get_Created() { }

	public string get_Description() { }

	public string get_ExchangeSchema() { }

	public string get_IconUrl() { }

	public string get_IconUrlLarge() { }

	public int get_Id() { }

	public bool get_IsGenerator() { }

	public int get_LocalBasePrice() { }

	public string get_LocalBasePriceFormatted() { }

	public int get_LocalPrice() { }

	public string get_LocalPriceFormatted() { }

	public bool get_Marketable() { }

	public DateTime get_Modified() { }

	public string get_Name() { }

	public string get_PriceCategory() { }

	[IteratorStateMachine(typeof(<get_Properties>d__34))]
	public IEnumerable<KeyValuePair`2<String, String>> get_Properties() { }

	public bool get_Tradable() { }

	public string get_Type() { }

	public bool GetBoolProperty(string name) { }

	public virtual int GetHashCode() { }

	public T GetProperty(string name) { }

	public string GetProperty(string name) { }

	public InventoryRecipe[] GetRecipes() { }

	public InventoryRecipe[] GetRecipesContainingThis() { }

	public static bool op_Equality(InventoryDef a, InventoryDef b) { }

	public static bool op_Inequality(InventoryDef a, InventoryDef b) { }

}

