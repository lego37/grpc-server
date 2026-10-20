namespace Uncapped;

[DisplayName("Play Animation Sync Trigger")]
public class AnimationSyncTriggerEventConfig : LoopEventData<AnimationSyncTriggerEventConfig>
{
	public ParentEventReference AnimationReference; //Field offset: 0x18
	public MonoBehaviour TargetToSync; //Field offset: 0x20
	public SyncAnimationClipSource AnimationSource; //Field offset: 0x28
	public TextAsset AnimationBytes; //Field offset: 0x30

	public AnimationSyncTriggerEventConfig() { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public static List<ValueDropdownItem> GetEventDropDownItems(IUnitEventData[] events, IUnitEventData exclusion) { }

	public virtual void Trigger(EventContext eventContext) { }

}

