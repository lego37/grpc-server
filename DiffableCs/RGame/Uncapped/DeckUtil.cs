namespace Uncapped;

[Extension]
public static class DeckUtil
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IntKey`1<UnitType>, Boolean> <>9__1_0; //Field offset: 0x8
		public static Func<IntKey`1<UnitType>, Boolean> <>9__2_0; //Field offset: 0x10
		public static Func<ActiveAbilityGroup, UInt32> <>9__7_1; //Field offset: 0x18
		public static Func<ActiveAbilityGroup, UInt32> <>9__7_0; //Field offset: 0x20
		public static Func<IntKey`1<UnitType>, Boolean> <>9__8_0; //Field offset: 0x28
		public static Func<IntKey`1<UnitType>, IntKey`1<FactionType>> <>9__8_1; //Field offset: 0x30
		public static Func<IGrouping`2<IntKey`1<FactionType>, IntKey`1<UnitType>>, Int32> <>9__8_2; //Field offset: 0x38
		public static Func<IGrouping`2<IntKey`1<FactionType>, IntKey`1<UnitType>>, IntKey`1<FactionType>> <>9__8_3; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool <GetDeckDominantFaction>b__8_0(IntKey<UnitType> a) { }

		internal IntKey<FactionType> <GetDeckDominantFaction>b__8_1(IntKey<UnitType> unit) { }

		internal int <GetDeckDominantFaction>b__8_2(IGrouping<IntKey`1<FactionType>, IntKey`1<UnitType>> group) { }

		internal IntKey<FactionType> <GetDeckDominantFaction>b__8_3(IGrouping<IntKey`1<FactionType>, IntKey`1<UnitType>> group) { }

		internal uint <GetNumActiveAbilities>b__7_0(ActiveAbilityGroup a) { }

		internal uint <GetNumActiveAbilities>b__7_1(ActiveAbilityGroup a) { }

		internal bool <IsEmpty>b__2_0(IntKey<UnitType> u) { }

		internal bool <IsFull>b__1_0(IntKey<UnitType> u) { }

	}

	private static SparseSet DeckActiveAbilitiesSparseSet; //Field offset: 0x0

	public static string GenerateHashFromDeckUnits(IntKey<UnitType>[] units) { }

	[Extension]
	public static IntKey<FactionType> GetDeckDominantFaction(Deck deck) { }

	[Extension]
	public static int GetNumActiveAbilities(Deck deck, StaticGameData staticGameData, EntityConfig equippingEntityConfig, EntityConfig replacingEntityConfig) { }

	[Extension]
	public static bool IsEmpty(Deck deck) { }

	[Extension]
	public static bool IsFull(Deck deck) { }

	[Extension]
	public static bool IsUnitAlreadyInDeck(Deck deck, IntKey<UnitType> unitType) { }

	[Extension]
	public static bool IsValid(Deck deck, StaticGameData staticGameData, AccountService accountService) { }

	public static void PopulateDeckWithAvailableUnits(IDeckSelector deckSelector, StaticGameData staticData, AccountService accountService) { }

	[Extension]
	public static bool TryGetUnitIndex(Deck deck, IntKey<UnitType> unitType, out int index) { }

	[Extension]
	public static bool ValidateAndFixDeck(Deck deck, StaticGameData staticGameData, AccountService accountService) { }

}

