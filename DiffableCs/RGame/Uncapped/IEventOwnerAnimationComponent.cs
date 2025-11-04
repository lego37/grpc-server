namespace Uncapped;

public interface IEventOwnerAnimationComponent
{

	public AnimationEventRunTime ActiveAnimation
	{
		 get { } //Length: 0
	}

	public AnimancerComponent Animancer
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public void AnimancerTimelineEventTrigger(int labelID) { }

	public AnimationEventRunTime get_ActiveAnimation() { }

	public AnimancerComponent get_Animancer() { }

	public bool get_IsActive() { }

	public AnimationEventRunTime Play(IEventRequirementMonitor eventRequirement, AnimationEventConfig eventConfig, EventContext context) { }

	public void StopPlaying() { }

}

