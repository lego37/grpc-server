namespace Uncapped;

public abstract class OverrideToProto : BaseToProto<T, T1>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T, T1> <>9; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__3_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <GetConverterList>b__3_0(Type x) { }

	}

	[SerializeReference]
	protected IToProtoConverter _baseConverter; //Field offset: 0x0

	protected OverrideToProto`2() { }

	private IEnumerable<Type> GetConverterList() { }

	public virtual void Inject(ClientGlobalConfigDefinition clientGlobalConfig) { }

	protected virtual T1 ToProto(T source) { }

}

