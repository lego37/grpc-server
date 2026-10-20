namespace Animancer;

public class AnimatedInt : AnimatedProperty<Job, Int32>
{
	internal struct Job : IAnimationJob
	{
		public NativeArray<PropertyStreamHandle> properties; //Field offset: 0x0
		public NativeArray<Int32> values; //Field offset: 0x10

		public override void ProcessAnimation(AnimationStream stream) { }

		public override void ProcessRootMotion(AnimationStream stream) { }

	}


	public AnimatedInt(IAnimancerComponent animancer, int propertyCount, NativeArrayOptions options = 1) { }

	public AnimatedInt(IAnimancerComponent animancer, string propertyName) { }

	public AnimatedInt(IAnimancerComponent animancer, String[] propertyNames) { }

	protected virtual void CreateJob() { }

}

