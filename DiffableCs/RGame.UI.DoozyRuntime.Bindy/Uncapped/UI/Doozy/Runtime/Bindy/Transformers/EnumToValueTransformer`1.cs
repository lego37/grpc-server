namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

public abstract class EnumToValueTransformer : ValueTransformer, ISerializeTypeTransformer
{
	internal struct EnumKeyValuePair
	{
		public int Key; //Field offset: 0x0
		public T Value; //Field offset: 0x0

	}

	[SerializeField]
	protected T _defaultValue; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private SerializableType <EnumType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private EnumKeyValuePair<T>[] <EnumValues>k__BackingField; //Field offset: 0x0

	public T DefaultValue
	{
		 get { } //Length: 4
	}

	public virtual string description
	{
		 get { } //Length: 456
	}

	public SerializableType EnumType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public private EnumKeyValuePair<T>[] EnumValues
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 243
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 278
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

	protected EnumToValueTransformer`1() { }

	public T get_DefaultValue() { }

	public virtual string get_description() { }

	[CompilerGenerated]
	public SerializableType get_EnumType() { }

	[CompilerGenerated]
	public EnumKeyValuePair<T>[] get_EnumValues() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	[CompilerGenerated]
	public void set_EnumType(SerializableType value) { }

	[CompilerGenerated]
	private void set_EnumValues(EnumKeyValuePair<T>[] value) { }

	public T Transform(Enum enumValue) { }

	public virtual object Transform(object source, object target) { }

	public virtual object TransformForBindingCompatability(object source, object target) { }

	private object TransformHelper(object source, bool isForBindingCompatability) { }

	private override string Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.get_BackingFieldName() { }

	private override SerializableType Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.get_SerializableType() { }

	private override void Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.set_SerializableType(SerializableType value) { }

}

