namespace Uncapped;

public class MonoEventProvider : MonoBehaviour, IMonoEventProvider
{
	[CompilerGenerated]
	private Action <OnDestoryEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Action <OnDisableEvent>k__BackingField; //Field offset: 0x28

	public override Action OnDestoryEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override Action OnDisableEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public MonoEventProvider() { }

	public void CleanUp() { }

	private static void CleanUpInterface(object inst) { }

	[CompilerGenerated]
	public override Action get_OnDestoryEvent() { }

	[CompilerGenerated]
	public override Action get_OnDisableEvent() { }

	public void Init() { }

	private static void InitInterface(object inst) { }

	private static void LoopAllField(object inst, Type type, Action<Object> action) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	private static void SelfAndBaseClass(object inst, Action<Object> action) { }

	[CompilerGenerated]
	public override void set_OnDestoryEvent(Action value) { }

	[CompilerGenerated]
	public override void set_OnDisableEvent(Action value) { }

}

