namespace Doozy.Runtime.Reactor.Internal;

public abstract class DynamicReaction : Reaction
{
	[CompilerGenerated]
	private Type <typeOfPropertyType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Type <typeOfValueType>k__BackingField; //Field offset: 0x0
	[SerializeField]
	protected private T2 FromValue; //Field offset: 0x0
	[SerializeField]
	protected private T2 ToValue; //Field offset: 0x0
	[SerializeField]
	protected private T2 CurrentValue; //Field offset: 0x0
	[CompilerGenerated]
	private PropertyGetter<T1> <getter>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private PropertySetter<T1> <setter>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private T2[] <cycleValues>k__BackingField; //Field offset: 0x0
	public ReactionCallback<T2> OnValueChangedCallback; //Field offset: 0x0

	public T2 currentValue
	{
		 get { } //Length: 14
	}

	protected T2 cycleFrom
	{
		 get { } //Length: 93
	}

	protected T2 cycleTo
	{
		 get { } //Length: 92
	}

	protected T2[] cycleValues
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public T2 fromValue
	{
		 get { } //Length: 14
	}

	public PropertyGetter<T1> getter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public PropertySetter<T1> setter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public T2 toValue
	{
		 get { } //Length: 14
	}

	internal Type typeOfPropertyType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	internal Type typeOfValueType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	protected DynamicReaction`2() { }

	protected virtual void ComputeNormal() { }

	protected virtual void ComputePingPong() { }

	protected virtual void ComputeShake() { }

	protected virtual void ComputeSpring() { }

	public T2 get_currentValue() { }

	protected T2 get_cycleFrom() { }

	protected T2 get_cycleTo() { }

	[CompilerGenerated]
	protected T2[] get_cycleValues() { }

	public T2 get_fromValue() { }

	[CompilerGenerated]
	public PropertyGetter<T1> get_getter() { }

	[CompilerGenerated]
	public PropertySetter<T1> get_setter() { }

	public T2 get_toValue() { }

	[CompilerGenerated]
	internal Type get_typeOfPropertyType() { }

	[CompilerGenerated]
	internal Type get_typeOfValueType() { }

	public abstract float GetProgressAtValue(T2 value) { }

	public override Reaction Play(T2 from, T2 to, bool reversed = false) { }

	public override Reaction PlayFromValue(T2 value, bool relative = false) { }

	public override Reaction PlayToValue(T2 value, bool relative = false) { }

	public virtual void Reset() { }

	[CompilerGenerated]
	protected void set_cycleValues(T2[] value) { }

	[CompilerGenerated]
	public void set_getter(PropertyGetter<T1> value) { }

	[CompilerGenerated]
	public void set_setter(PropertySetter<T1> value) { }

	[CompilerGenerated]
	internal void set_typeOfPropertyType(Type value) { }

	[CompilerGenerated]
	internal void set_typeOfValueType(Type value) { }

	public abstract Reaction SetFrom(T2 value, bool relative = false) { }

	public abstract Reaction SetTo(T2 value, bool relative = false) { }

	public override Reaction SetValue(T2 value) { }

	public virtual void Stop(bool silent = false, bool recycle = false) { }

}

