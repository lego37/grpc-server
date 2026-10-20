namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

public abstract class IntKeyToValueTransformer : ValueTransformer, ISerializeTypeTransformer
{
	internal struct IdValuePair
	{
		public uint Id; //Field offset: 0x0
		public T Value; //Field offset: 0x0

		public IdValuePair(uint id, T value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private SerializableType <IntKeyType>k__BackingField; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Fallback if source doesn't match to an intkey")]
	protected T _defaultValue; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private IdValuePair<T>[] <IntKeyValues>k__BackingField; //Field offset: 0x0

	public virtual string description
	{
		 get { } //Length: 246
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 243
	}

	public SerializableType IntKeyType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public private IdValuePair<T>[] IntKeyValues
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 277
	}

	private override string Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.BackingFieldName
	{
		private get { } //Length: 126
	}

	private override SerializableType Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.SerializableType
	{
		private get { } //Length: 5
		private set { } //Length: 82
	}

	protected IntKeyToValueTransformer`1() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	[CompilerGenerated]
	public SerializableType get_IntKeyType() { }

	[CompilerGenerated]
	public IdValuePair<T>[] get_IntKeyValues() { }

	protected virtual Type[] get_toTypes() { }

	[CompilerGenerated]
	public void set_IntKeyType(SerializableType value) { }

	[CompilerGenerated]
	private void set_IntKeyValues(IdValuePair<T>[] value) { }

	public virtual object Transform(object source, object target) { }

	public virtual object TransformForBindingCompatability(object source, object target) { }

	private object TransformHelper(object source, bool isForBindingCompatability) { }

	private override string Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.get_BackingFieldName() { }

	private override SerializableType Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.get_SerializableType() { }

	private override void Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.set_SerializableType(SerializableType value) { }

}

