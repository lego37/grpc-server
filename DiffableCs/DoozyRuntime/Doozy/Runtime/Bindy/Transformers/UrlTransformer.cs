namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Url", menuName = "Doozy/Bindy/Transformer/Url", order = -950)]
public class UrlTransformer : ValueTransformer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Parameter, KeyValuePair`2<String, String>> <>9__9_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, String>, String> <>9__10_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <AddParametersToUrl>b__10_0(KeyValuePair<String, String> x) { }

		internal KeyValuePair<String, String> <Transform>b__9_0(Parameter parameter) { }

	}

	internal class Parameter
	{
		public string Name; //Field offset: 0x10
		public string Value; //Field offset: 0x18

		public Parameter() { }

	}

	[SerializeField]
	private List<Parameter> Parameters; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	public List<Parameter> parameters
	{
		 get { } //Length: 5
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public UrlTransformer() { }

	private static string AddParametersToUrl(string url, IEnumerable<KeyValuePair`2<String, String>> parameters) { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public List<Parameter> get_parameters() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

