namespace Animancer;

public class AnimatedFloat : AnimatedProperty<Job, Single>
{
	internal struct Job : IAnimationJob
	{
		public NativeArray<PropertyStreamHandle> properties; //Field offset: 0x0
		public NativeArray<Single> values; //Field offset: 0x10

		public override void ProcessAnimation(AnimationStream stream) { }

		public override void ProcessRootMotion(AnimationStream stream) { }

	}


	public AnimatedFloat(IAnimancerComponent animancer, int propertyCount, NativeArrayOptions options = 1) { }

	public AnimatedFloat(IAnimancerComponent animancer, string propertyName) { }

	public AnimatedFloat(IAnimancerComponent animancer, String[] propertyNames) { }

	protected virtual void CreateJob() { }

}

