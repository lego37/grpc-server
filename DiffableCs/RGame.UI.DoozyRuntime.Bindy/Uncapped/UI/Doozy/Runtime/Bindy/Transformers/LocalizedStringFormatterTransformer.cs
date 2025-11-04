namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "LocalizedStringFormatter", menuName = "Doozy/Bindy/Transformer/Uncapped/LocalizedStringFormatter", order = -950)]
public class LocalizedStringFormatterTransformer : ValueTransformer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LocalizedString, String> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <Transform>b__7_0(LocalizedString localizedString) { }

	}

	[SerializeField]
	private LocalizedString _formatString; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 975
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public LocalizedStringFormatterTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

