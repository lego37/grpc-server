namespace Uncapped;

[DisplayName("List (Multiple Events)")]
public class EventDataList : LoopEventData<EventDataList>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IUnitEventData, Boolean> <>9__2_0; //Field offset: 0x8
		public static Func<IUnitEventData, IEnumerable`1<IUnitEventData>> <>9__6_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <get_IsValid>b__2_0(IUnitEventData e) { }

		internal IEnumerable<IUnitEventData> <RecursivelyEnumerateChildren>b__6_0(IUnitEventData e) { }

	}

	[SerializeReference]
	public IUnitEventData[] Events; //Field offset: 0x18

	public virtual bool IsValid
	{
		 get { } //Length: 406
	}

	public EventDataList() { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public virtual bool get_IsValid() { }

	public bool HasEvent() { }

	public virtual bool HasProperty() { }

	public virtual void InitKey(ref int level) { }

	protected virtual IEnumerable<IUnitEventData> RecursivelyEnumerateChildren() { }

	protected virtual void RecursivelyGetAllForChildren(List<TUnitEventData> output) { }

	protected virtual bool RecursivelyTryFindFirstInChildren(out TUnitEventData found, Predicate<TUnitEventData> predicate = null) { }

	public virtual void Trigger(EventContext eventContext) { }

}

