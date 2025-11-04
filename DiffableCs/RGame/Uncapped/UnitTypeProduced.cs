namespace Uncapped;

public class UnitTypeProduced : Condition
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public UnitTypeProduced <>4__this; //Field offset: 0x10
		public UIFocusContextValues focus; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal void <FetchContextValue>b__1(AbilityButtonAction button) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_1
	{
		public List<String> hotKeyNames; //Field offset: 0x10

		public <>c__DisplayClass13_1() { }

		internal void <FetchContextValue>b__0(AbilityButtonAction button) { }

	}

	public IntKey<UnitType> UnitType; //Field offset: 0x18
	public LabelFilter Filter; //Field offset: 0x20
	[Tooltip("Use to filter unit types that should be included/excluded from button contexts, such as hotkeys and highlights. Helpful for when there are more applicable unit types than supported variables for the objective string text, for example.")]
	public UnitTypeLabelFilter UnitTypeButtonFilter; //Field offset: 0x28
	public int RequiredCountNumber; //Field offset: 0x30
	public AssetReference Highlight; //Field offset: 0x38
	private StringVariable _producedCount; //Field offset: 0x40
	private StringVariable _requireCount; //Field offset: 0x48
	private StringVariable[] _hotKeyNames; //Field offset: 0x50
	private StringVariable _hotKeyName; //Field offset: 0x58
	private StringVariable _unitName; //Field offset: 0x60
	private CommandPanel _commandPanel; //Field offset: 0x68

	public UnitTypeProduced() { }

	protected bool AnyUnitType() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

