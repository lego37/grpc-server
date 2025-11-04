namespace Animancer;

public class AnimatedBool : AnimatedProperty<Job, Boolean>
{
	internal struct Job : IAnimationJob
	{
		public NativeArray<PropertyStreamHandle> properties; //Field offset: 0x0
		public NativeArray<Boolean> values; //Field offset: 0x10

		public override void ProcessAnimation(AnimationStream stream) { }

		public override void ProcessRootMotion(AnimationStream stream) { }

	}


	public AnimatedBool(IAnimancerComponent animancer, int propertyCount, NativeArrayOptions options = 1) { }

	public AnimatedBool(IAnimancerComponent animancer, string propertyName) { }

	public AnimatedBool(IAnimancerComponent animancer, String[] propertyNames) { }

	protected virtual void CreateJob() { }

}

