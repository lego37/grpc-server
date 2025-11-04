namespace Uncapped;

[DefaultMember("Item")]
public class Deck
{
	[CompilerGenerated]
	private sealed class <GetValidAbilities>d__76 : IEnumerable<ActiveAbilityGroup>, IEnumerable, IEnumerator<ActiveAbilityGroup>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ActiveAbilityGroup <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Deck <>4__this; //Field offset: 0x28
		private StaticGameData staticGameData; //Field offset: 0x30
		public StaticGameData <>3__staticGameData; //Field offset: 0x38
		private AccountService accountService; //Field offset: 0x40
		public AccountService <>3__accountService; //Field offset: 0x48
		private Enumerator<IntKey<ActiveAbilityGroup>> <>7__wrap1; //Field offset: 0x50

		private override ActiveAbilityGroup System.Collections.Generic.IEnumerator<Uncapped.ActiveAbilityGroup>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetValidAbilities>d__76(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ActiveAbilityGroup> System.Collections.Generic.IEnumerable<Uncapped.ActiveAbilityGroup>.GetEnumerator() { }

		[DebuggerHidden]
		private override ActiveAbilityGroup System.Collections.Generic.IEnumerator<Uncapped.ActiveAbilityGroup>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetValidUnitsForSlot>d__73 : IEnumerable<UnitType>, IEnumerable, IEnumerator<UnitType>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private UnitType <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private StaticGameData staticGameData; //Field offset: 0x28
		public StaticGameData <>3__staticGameData; //Field offset: 0x30
		private int slotIndex; //Field offset: 0x38
		public int <>3__slotIndex; //Field offset: 0x3C
		private bool allowUnlockedUnitsOnly; //Field offset: 0x40
		public bool <>3__allowUnlockedUnitsOnly; //Field offset: 0x41
		private AccountService accountService; //Field offset: 0x48
		public AccountService <>3__accountService; //Field offset: 0x50
		private DeckConfiguration <deckConfigReference>5__2; //Field offset: 0x58
		private IEnumerator<EntityConfig> <>7__wrap2; //Field offset: 0x60

		private override UnitType System.Collections.Generic.IEnumerator<Uncapped.UnitType>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetValidUnitsForSlot>d__73(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<UnitType> System.Collections.Generic.IEnumerable<Uncapped.UnitType>.GetEnumerator() { }

		[DebuggerHidden]
		private override UnitType System.Collections.Generic.IEnumerator<Uncapped.UnitType>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[AttributeUsage(AttributeTargets::Property (128))]
	[Conditional("UNITY_EDITOR")]
	internal class AbilitySlotEditorAttribute : Attribute
	{

		public AbilitySlotEditorAttribute() { }

	}

	[AttributeUsage(AttributeTargets::Property (128))]
	[Conditional("UNITY_EDITOR")]
	internal class DeckSlotEditorAttribute : Attribute
	{

		public DeckSlotEditorAttribute() { }

	}

	[SerializeField]
	private string _name; //Field offset: 0x10
	private SortedSet<IntKey`1<ActiveAbilityGroup>> _cachedSelectableAbilities; //Field offset: 0x18
	private bool _cacheDirty; //Field offset: 0x20
	public Action Changed; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private IntKey<UnitType>[] _units; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private IntKey<ActiveAbilityGroup>[] _activeAbilities; //Field offset: 0x38
	private StringBuilder _deckStringBuilder; //Field offset: 0x40

	public uint AbilitySlot1
	{
		 get { } //Length: 115
		 set { } //Length: 125
	}

	public uint AbilitySlot2
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public uint AbilitySlot3
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public uint AbilitySlot4
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public IntKey<ActiveAbilityGroup>[] ActiveAbilities
	{
		 get { } //Length: 5
	}

	public uint DeckSlot0
	{
		 get { } //Length: 115
		 set { } //Length: 125
	}

	public uint DeckSlot1
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public uint DeckSlot2
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public uint DeckSlot3
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public uint DeckSlot4
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public uint DeckSlot5
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public uint DeckSlot6
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public uint DeckSlot7
	{
		 get { } //Length: 115
		 set { } //Length: 127
	}

	public bool IsEmpty
	{
		 get { } //Length: 289
	}

	public uint Item
	{
		 get { } //Length: 972
		 set { } //Length: 272
	}

	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public IntKey<UnitType>[] Units
	{
		 get { } //Length: 5
	}

	public Deck() { }

	public bool AutoAssignAbilities(StaticGameData staticGameData, AccountService accountService) { }

	public void ClearDuplicatesForAbilitySlot(int slotIndex) { }

	public void ClearDuplicatesForUnitSlot(int slotIndex) { }

	private void CompactDeck(StaticGameData staticGameData) { }

	public void CopyFromDeck(Deck fromDeck) { }

	public static Deck CreateFromSimDeck(SimDeck simDeck) { }

	public static Deck FromProto(Deck deckProto) { }

	public uint get_AbilitySlot1() { }

	public uint get_AbilitySlot2() { }

	public uint get_AbilitySlot3() { }

	public uint get_AbilitySlot4() { }

	public IntKey<ActiveAbilityGroup>[] get_ActiveAbilities() { }

	public uint get_DeckSlot0() { }

	public uint get_DeckSlot1() { }

	public uint get_DeckSlot2() { }

	public uint get_DeckSlot3() { }

	public uint get_DeckSlot4() { }

	public uint get_DeckSlot5() { }

	public uint get_DeckSlot6() { }

	public uint get_DeckSlot7() { }

	public bool get_IsEmpty() { }

	public uint get_Item(int slotIndex) { }

	public string get_Name() { }

	public IntKey<UnitType>[] get_Units() { }

	public static string GetDebugDisplayName(int index, DeckConfiguration deckConfiguration) { }

	private SortedSet<IntKey`1<ActiveAbilityGroup>> GetSelectableAbilities(StaticGameData staticGameData, AccountService accountService) { }

	private int GetSlotIndexByFlag(DeckSlotFlags flag, StaticGameData staticGameData) { }

	[IteratorStateMachine(typeof(<GetValidAbilities>d__76))]
	public IEnumerable<ActiveAbilityGroup> GetValidAbilities(StaticGameData staticGameData, AccountService accountService) { }

	[IteratorStateMachine(typeof(<GetValidUnitsForSlot>d__73))]
	public IEnumerable<UnitType> GetValidUnitsForSlot(int slotIndex, StaticGameData staticGameData, AccountService accountService, bool allowUnlockedUnitsOnly = true) { }

	public void InvalidateSelectableAbilityCache() { }

	private bool IsUnitDuplicatedInDeck(IntKey<UnitType> unit) { }

	private bool IsValidSlot(IntKey<UnitType> unit, int slotIndex, StaticGameData staticGameData, AccountService accountService, bool allowLockedUnits = false) { }

	public bool LoadFromHexString(string hexString, bool isDebug) { }

	private void ResetAbilitySlot(int slotIndex) { }

	private void ResetUnitSlot(int slotIndex) { }

	private bool ResetUnusedAbilities(ISet<IntKey`1<ActiveAbilityGroup>> selectableAbilities) { }

	public void set_AbilitySlot1(uint value) { }

	public void set_AbilitySlot2(uint value) { }

	public void set_AbilitySlot3(uint value) { }

	public void set_AbilitySlot4(uint value) { }

	public void set_DeckSlot0(uint value) { }

	public void set_DeckSlot1(uint value) { }

	public void set_DeckSlot2(uint value) { }

	public void set_DeckSlot3(uint value) { }

	public void set_DeckSlot4(uint value) { }

	public void set_DeckSlot5(uint value) { }

	public void set_DeckSlot6(uint value) { }

	public void set_DeckSlot7(uint value) { }

	public void set_Item(int slotIndex, uint value) { }

	public void set_Name(string value) { }

	public void SwapAbilities(int index1, int index2) { }

	public string ToHexString() { }

	public Deck ToProtoBuildtime(Cosmetics cosmetics) { }

	public Deck ToProtoRuntime(StaticGameData staticGameData, AccountService accountService, Cosmetics cosmetics, bool allowLockedUnits = false) { }

	private Deck ToProtoShared() { }

	public void TryEquipUnit(IntKey<UnitType> unit, StaticGameData staticGameData) { }

	public void UpdateAbilitySlot(int index, IntKey<ActiveAbilityGroup> ability) { }

	public void UpdateUnitSlot(int index, IntKey<UnitType> unitType) { }

	public bool ValidateSlot(int slotIndex, StaticGameData staticGameData, AccountService accountService) { }

}

