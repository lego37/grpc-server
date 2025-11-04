namespace Uncapped;

[DisplayName("Play Animation Trigger")]
public class AnimationTriggerEventConfig : LoopEventData<AnimationTriggerEventConfig>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AnimationTimeLine, IUnitEventData> <>9__8_0; //Field offset: 0x8
		public static Func<IUnitEventData, IEnumerable`1<IUnitEventData>> <>9__8_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IUnitEventData <RecursivelyEnumerateChildren>b__8_0(AnimationTimeLine at) { }

		internal IEnumerable<IUnitEventData> <RecursivelyEnumerateChildren>b__8_1(IUnitEventData e) { }

	}

	public ParentEventReference AnimationReference; //Field offset: 0x18
	public bool RepresentivieOnly; //Field offset: 0x20
	public AnimationTimeLine[] TimeLineEvents; //Field offset: 0x28

	public virtual bool IsValid
	{
		 get { } //Length: 3
	}

	public AnimationTriggerEventConfig() { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public virtual bool get_IsValid() { }

	public static List<ValueDropdownItem> GetEventDropDownItems(IUnitEventData[] events, IUnitEventData exclusion) { }

	public virtual bool HasProperty() { }

	protected virtual IEnumerable<IUnitEventData> RecursivelyEnumerateChildren() { }

	protected virtual void RecursivelyGetAllForChildren(List<TUnitEventData> output) { }

	protected virtual bool RecursivelyTryFindFirstInChildren(out TUnitEventData found, Predicate<TUnitEventData> predicate = null) { }

	public virtual void Trigger(EventContext eventContext) { }

}

