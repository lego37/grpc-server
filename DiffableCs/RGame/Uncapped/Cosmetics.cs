namespace Uncapped;

public class Cosmetics
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public IntKey<CosmeticSlot> slot; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <GetEquippedCosmetic>b__0(SavedCosmetic item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public IntKey<CosmeticSlot> slot; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <EquipCosmeticAsset>b__0(SavedCosmetic item) { }

		internal bool <EquipCosmeticAsset>b__1(SavedCosmetic item) { }

	}

	[IsReadOnly]
	internal struct CosmeticChangedEvent
	{
		[CompilerGenerated]
		private readonly IntKey<CosmeticSlot> <Slot>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly IntKey<CosmeticItem> <PreviousItem>k__BackingField; //Field offset: 0x4
		[CompilerGenerated]
		private readonly IntKey<CosmeticItem> <NewItem>k__BackingField; //Field offset: 0x8

		public IntKey<CosmeticItem> NewItem
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public IntKey<CosmeticItem> PreviousItem
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public IntKey<CosmeticSlot> Slot
		{
			[CompilerGenerated]
			 get { } //Length: 3
		}

		public CosmeticChangedEvent(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> previousItem, IntKey<CosmeticItem> newItem) { }

		[CompilerGenerated]
		public IntKey<CosmeticItem> get_NewItem() { }

		[CompilerGenerated]
		public IntKey<CosmeticItem> get_PreviousItem() { }

		[CompilerGenerated]
		public IntKey<CosmeticSlot> get_Slot() { }

	}

	internal struct SavedCosmetic
	{
		[Tooltip("Cosmetic Slot")]
		public IntKey<CosmeticSlot> Slot; //Field offset: 0x0
		[Tooltip("Cosmetic Item")]
		public IntKey<CosmeticItem> Item; //Field offset: 0x4

		public SavedCosmetic(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> item) { }

	}

	[SerializeField]
	private List<SavedCosmetic> _savedItems; //Field offset: 0x10
	[CompilerGenerated]
	private Action<CosmeticChangedEvent> <Changed>k__BackingField; //Field offset: 0x18

	public Action<CosmeticChangedEvent> Changed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public List<SavedCosmetic> SavedItems
	{
		 get { } //Length: 5
	}

	public Cosmetics() { }

	public void EquipCosmeticAsset(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> itemKey) { }

	[CompilerGenerated]
	public Action<CosmeticChangedEvent> get_Changed() { }

	public List<SavedCosmetic> get_SavedItems() { }

	private IntKey<CosmeticItem> GetEquippedCosmetic(IntKey<CosmeticSlot> slot) { }

	[CompilerGenerated]
	public void set_Changed(Action<CosmeticChangedEvent> value) { }

	public bool TryGetEquippedCosmetic(IntKey<CosmeticSlot> slot, out IntKey<CosmeticItem>& itemKey) { }

	public bool TryResetInvalidCosmeticsToDefault() { }

}

