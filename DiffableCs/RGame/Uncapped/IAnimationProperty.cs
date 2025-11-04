namespace Uncapped;

public interface IAnimationProperty : IEventProperty
{

	public void Apply(IEventOwner data, AnimationEventRunTime state) { }

}

