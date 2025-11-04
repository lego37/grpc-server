namespace BugsnagUnity;

internal class Breadcrumbs : IBreadcrumbs
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Object>, String> <>9__7_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Object>, Object> <>9__7_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <Leave>b__7_0(KeyValuePair<String, Object> entry) { }

		internal object <Leave>b__7_1(KeyValuePair<String, Object> entry) { }

	}

	private readonly object _lock; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Configuration <Configuration>k__BackingField; //Field offset: 0x18
	private LinkedList<Breadcrumb> _breadcrumbs; //Field offset: 0x20

	private Configuration Configuration
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	internal Breadcrumbs(Configuration configuration) { }

	[CompilerGenerated]
	private Configuration get_Configuration() { }

	public override void Leave(string message, Dictionary<String, Object> metadata, BreadcrumbType type) { }

	public override void Leave(Breadcrumb breadcrumb) { }

	public override List<Breadcrumb> Retrieve() { }

}

