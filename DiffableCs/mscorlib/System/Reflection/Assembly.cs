namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_Assembly))]
[ComVisible(True)]
public class Assembly : ICustomAttributeProvider, ISerializable, _Assembly
{
	[CompilerGenerated]
	private sealed class <get_DefinedTypes>d__120 : IEnumerable<TypeInfo>, IEnumerable, IEnumerator<TypeInfo>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private TypeInfo <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Assembly <>4__this; //Field offset: 0x28
		private Type[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38

		private override TypeInfo System.Collections.Generic.IEnumerator<System.Reflection.TypeInfo>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_DefinedTypes>d__120(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TypeInfo> System.Collections.Generic.IEnumerable<System.Reflection.TypeInfo>.GetEnumerator() { }

		[DebuggerHidden]
		private override TypeInfo System.Collections.Generic.IEnumerator<System.Reflection.TypeInfo>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public class ResolveEventHolder
	{

		public ResolveEventHolder() { }

	}


	public override string CodeBase
	{
		 get { } //Length: 62
	}

	public override IEnumerable<TypeInfo> DefinedTypes
	{
		[IteratorStateMachine(typeof(<get_DefinedTypes>d__120))]
		 get { } //Length: 175
	}

	public override string EscapedCodeBase
	{
		 get { } //Length: 62
	}

	public override string FullName
	{
		 get { } //Length: 62
	}

	[MonoTODO]
	public bool IsFullyTrusted
	{
		 get { } //Length: 3
	}

	public override string Location
	{
		 get { } //Length: 62
	}

	internal override IntPtr MonoAssembly
	{
		internal get { } //Length: 62
	}

	public Assembly() { }

	private static Exception CreateNIE() { }

	public virtual bool Equals(object o) { }

	public override string get_CodeBase() { }

	[IteratorStateMachine(typeof(<get_DefinedTypes>d__120))]
	public override IEnumerable<TypeInfo> get_DefinedTypes() { }

	public override string get_EscapedCodeBase() { }

	public override string get_FullName() { }

	public bool get_IsFullyTrusted() { }

	public override string get_Location() { }

	internal override IntPtr get_MonoAssembly() { }

	public static Assembly GetAssembly(Type type) { }

	public static Assembly GetCallingAssembly() { }

	public override Object[] GetCustomAttributes(bool inherit) { }

	public override Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public static Assembly GetExecutingAssembly() { }

	public virtual int GetHashCode() { }

	public override ManifestResourceInfo GetManifestResourceInfo(string resourceName) { }

	public override Stream GetManifestResourceStream(string name) { }

	public override Module GetModule(string name) { }

	public override Module[] GetModules(bool getResourceModules) { }

	internal override Module[] GetModulesInternal() { }

	public override AssemblyName GetName(bool copiedName) { }

	public override AssemblyName GetName() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override Type GetType(string name) { }

	public override Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	public override Type GetType(string name, bool throwOnError) { }

	public override Type[] GetTypes() { }

	internal override Type[] GetTypes(bool exportedOnly) { }

	internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase) { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	public static Assembly Load(string assemblyString) { }

	private static Assembly load_with_partial_name(string name, Evidence e) { }

	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence) { }

	internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior) { }

	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	public static Assembly LoadWithPartialName(string partialName) { }

	public static bool op_Equality(Assembly left, Assembly right) { }

	public static bool op_Inequality(Assembly left, Assembly right) { }

	public static Assembly ReflectionOnlyLoad(string assemblyString) { }

	public virtual string ToString() { }

}

