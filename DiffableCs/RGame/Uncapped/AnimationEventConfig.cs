namespace Uncapped;

[DisplayName("Play Animation")]
public class AnimationEventConfig : LoopEventData<AnimationEventConfig>
{
	[SerializeReference]
	public ClipSelection Clip; //Field offset: 0x18
	public AnimationSimSyncMode SimSyncMode; //Field offset: 0x20
	private List<CallbackEventLabel> _timelineCallBackList; //Field offset: 0x28
	[SerializeReference]
	public IAnimationProperty[] Properties; //Field offset: 0x30
	[SerializeReference]
	public IEventProperty[] StaticProperties; //Field offset: 0x38

	public List<CallbackEventLabel> AnimationTimelineCallBacks
	{
		 get { } //Length: 1894
	}

	public virtual bool IsValid
	{
		 get { } //Length: 584
	}

	public AnimationEventConfig() { }

	public virtual IEventHandle CreateEventHandle(EventContext eventContext) { }

	public List<CallbackEventLabel> get_AnimationTimelineCallBacks() { }

	public virtual bool get_IsValid() { }

	public ClipTransition GetReferenceClip() { }

	public bool GetStaticProperty(out T outProp) { }

	public virtual bool HasProperty() { }

	public void Play(EventContext eventContext) { }

	public virtual void Trigger(EventContext eventContext) { }

}

