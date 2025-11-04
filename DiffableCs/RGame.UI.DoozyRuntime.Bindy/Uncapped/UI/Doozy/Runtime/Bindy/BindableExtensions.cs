namespace Uncapped.UI.Doozy.Runtime.Bindy;

[Extension]
public static class BindableExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, String> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <CanSendTo>b__2_0(Type type) { }

	}


	[Extension]
	public static bool CanSendTo(Bindable sourceBindable, Bindable targetBindable, out string compatibilityError, out string fixHint) { }

	[Extension]
	public static Bindable Clone(Bindable source) { }

	[Extension]
	public static void SetTargetFromMemberInfo(Bindable bindable, object targetObject, MemberInfo memberInfo) { }

}

