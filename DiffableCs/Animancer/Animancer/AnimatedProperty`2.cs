namespace Animancer;

[DefaultMember("Item")]
public abstract class AnimatedProperty : AnimancerJob<TJob>, IDisposable
{
	protected NativeArray<PropertyStreamHandle> _Properties; //Field offset: 0x0
	protected NativeArray<TValue> _Values; //Field offset: 0x0

	public TValue Item
	{
		 get { } //Length: 188
	}

	public TValue Value
	{
		 get { } //Length: 159
	}

	public AnimatedProperty`2(IAnimancerComponent animancer, int propertyCount, NativeArrayOptions options = 1) { }

	public AnimatedProperty`2(IAnimancerComponent animancer, string propertyName) { }

	public AnimatedProperty`2(IAnimancerComponent animancer, String[] propertyNames) { }

	protected abstract void CreateJob() { }

	public virtual void Destroy() { }

	protected override void Dispose() { }

	public TValue get_Item(int index) { }

	public TValue get_Value() { }

	public TValue GetValue(int index) { }

	public void GetValues(ref TValue[] values) { }

	public TValue[] GetValues() { }

	public void InitializeProperty(Animator animator, int index, string name) { }

	public void InitializeProperty(Animator animator, int index, Transform transform, Type type, string name) { }

	public static TValue op_Implicit(AnimatedProperty<TJob, TValue> properties) { }

	private override void System.IDisposable.Dispose() { }

}

