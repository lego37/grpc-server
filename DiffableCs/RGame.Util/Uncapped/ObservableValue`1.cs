namespace Uncapped;

public class ObservableValue
{
	internal struct ValueChangedArgs
	{
		[CompilerGenerated]
		private readonly T <PrevValue>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly T <NewValue>k__BackingField; //Field offset: 0x0

		public T NewValue
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
		}

		public T PrevValue
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 3
		}

		public ValueChangedArgs(T prevValue, T newValue) { }

		[CompilerGenerated]
		[IsReadOnly]
		public T get_NewValue() { }

		[CompilerGenerated]
		[IsReadOnly]
		public T get_PrevValue() { }

	}

	private T _value; //Field offset: 0x0
	private Action<ValueChangedArgs<T>> _valueChanged; //Field offset: 0x0

	public ObservableValue`1(T value) { }

	public T Get() { }

	public void Observe(Action<ValueChangedArgs<T>> onValueChanged) { }

	public static T op_Implicit(ObservableValue<T> value) { }

	public void Set(T newValue) { }

	public virtual string ToString() { }

	public void Unobserve(Action<ValueChangedArgs<T>> onValueChanged) { }

}

