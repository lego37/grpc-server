namespace Steamworks;

public struct InventoryRecipe : IEquatable<InventoryRecipe>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Ingredient> <>9__4_0; //Field offset: 0x8
		public static Func<Ingredient, Boolean> <>9__4_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Ingredient <FromString>b__4_0(string x) { }

		internal bool <FromString>b__4_1(Ingredient x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public InventoryDef inventoryDef; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal bool <ContainsIngredient>b__0(Ingredient x) { }

	}

	internal struct Ingredient
	{
		public int DefinitionId; //Field offset: 0x0
		public InventoryDef Definition; //Field offset: 0x8
		public int Count; //Field offset: 0x10

		internal static Ingredient FromString(string part) { }

	}

	public InventoryDef Result; //Field offset: 0x0
	public Ingredient[] Ingredients; //Field offset: 0x8
	public string Source; //Field offset: 0x10

	internal bool ContainsIngredient(InventoryDef inventoryDef) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(InventoryRecipe p) { }

	internal static InventoryRecipe FromString(string part, InventoryDef Result) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(InventoryRecipe a, InventoryRecipe b) { }

	public static bool op_Inequality(InventoryRecipe a, InventoryRecipe b) { }

}

