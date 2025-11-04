namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

public class EnumHasFlagTransformer : ValueTransformer, ISerializeTypeTransformer
{
	[CompilerGenerated]
	[SerializeField]
	private SerializableType <EnumType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private int <Flag>k__BackingField; //Field offset: 0x28

	public virtual string description
	{
		 get { } //Length: 271
	}

	public SerializableType EnumType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public int Flag
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 243
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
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

	public EnumHasFlagTransformer() { }

	public virtual string get_description() { }

	[CompilerGenerated]
	public SerializableType get_EnumType() { }

	[CompilerGenerated]
	public int get_Flag() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	[CompilerGenerated]
	public void set_EnumType(SerializableType value) { }

	[CompilerGenerated]
	public void set_Flag(int value) { }

	public virtual object Transform(object source, object target) { }

	public virtual object TransformForBindingCompatability(object source, object target) { }

	private object TransformHelper(object source, bool isForBindingCompatability) { }

	private override string Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.get_BackingFieldName() { }

	private override SerializableType Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.get_SerializableType() { }

	private override void Uncapped.UI.Doozy.Runtime.Bindy.Transformers.ISerializeTypeTransformer.set_SerializableType(SerializableType value) { }

}

