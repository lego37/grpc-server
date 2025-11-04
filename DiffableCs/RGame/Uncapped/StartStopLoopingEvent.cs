namespace Uncapped;

[DisplayName("Looping Event Set")]
public class StartStopLoopingEvent : LoopEventData<StartStopLoopingEvent>
{
	[SerializeReference]
	public IUnitLoopingEventData StartEventDataBlocking; //Field offset: 0x18
	[SerializeReference]
	public bool ConcurrentLoopStart; //Field offset: 0x20
	[SerializeReference]
	public PresentationLabelFilter StartFilter; //Field offset: 0x28
	[SerializeReference]
	public IUnitLoopingEventData LoopingEventData; //Field offset: 0x30
	[SerializeReference]
	public IUnitEventData StopEventData; //Field offset: 0x38

	public virtual bool IsValid
	{
		 get { } //Length: 3
	}

	public StartStopLoopingEvent() { }

	[CompilerGenerated]
	internal static IEnumerable<IUnitEventData> <RecursivelyEnumerateChildren>g__EnumerateAllFor|9_0(IUnitEventData unitEvent) { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public virtual bool get_IsValid() { }

	public virtual bool HasProperty() { }

	public virtual void InitKey(ref int level) { }

	protected virtual IEnumerable<IUnitEventData> RecursivelyEnumerateChildren() { }

	protected virtual void RecursivelyGetAllForChildren(List<TUnitEventData> output) { }

	protected virtual bool RecursivelyTryFindFirstInChildren(out TUnitEventData found, Predicate<TUnitEventData> predicate = null) { }

	public virtual void Trigger(EventContext eventContext) { }

}

