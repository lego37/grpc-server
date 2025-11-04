namespace Uncapped;

[DisplayName("Random Events")]
public class RandomEventConfig : UnitEventData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EventWithWeight, Boolean> <>9__3_0; //Field offset: 0x8
		public static Func<EventWithWeight, IEnumerable`1<IUnitEventData>> <>9__7_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <get_IsValid>b__3_0(EventWithWeight e) { }

		internal IEnumerable<IUnitEventData> <RecursivelyEnumerateChildren>b__7_0(EventWithWeight e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__6
	{
		public static readonly <>c__6<TUnitEventData> <>9; //Field offset: 0x0
		public static Func<EventWithWeight, IUnitEventData> <>9__6_0; //Field offset: 0x0

		private static <>c__6`1() { }

		public <>c__6`1() { }

		internal IUnitEventData <RecursivelyTryFindFirstInChildren>b__6_0(EventWithWeight ew) { }

	}

	public RandomEventData RandomEvent; //Field offset: 0x18
	private GenericRandomSelector<EventWithWeight> _sharedSelector; //Field offset: 0x20

	public virtual bool IsValid
	{
		 get { } //Length: 427
	}

	public RandomEventConfig() { }

	public virtual bool get_IsValid() { }

	public virtual bool HasProperty() { }

	public virtual void InitKey(ref int level) { }

	protected virtual IEnumerable<IUnitEventData> RecursivelyEnumerateChildren() { }

	protected virtual void RecursivelyGetAllForChildren(List<TUnitEventData> output) { }

	protected virtual bool RecursivelyTryFindFirstInChildren(out TUnitEventData found, Predicate<TUnitEventData> predicate = null) { }

	public virtual void Trigger(EventContext eventContext) { }

}

